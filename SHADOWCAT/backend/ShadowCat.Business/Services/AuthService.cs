using AutoMapper;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using ShadowCat.Business.Helpers;
using ShadowCat.Core.DTOs.Requests;
using ShadowCat.Core.DTOs.Responses;
using ShadowCat.Core.Entities;
using ShadowCat.Core.Interfaces.Repositories;
using ShadowCat.Core.Interfaces.Services;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using UserManagement.Core.DTOs.Response;

namespace ShadowCat.Business.Services
{
    public class AuthService : IAuthService
    {
        
        
            private readonly IUnitOfWork _unitOfWork;
            private readonly IMapper _mapper;
            private readonly IConfiguration _configuration;
            private readonly string _jwtSecret;
            private readonly int _jwtExpirationMinutes;
            private readonly int _refreshTokenExpirationDays;
        private readonly ICryptoService _cryptoService;

        public AuthService(
                IUnitOfWork unitOfWork,
                IMapper mapper,
                IConfiguration configuration,
                ICryptoService cryptoService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _configuration = configuration;


            // Configuration JWT - Exiger la configuration
            _jwtSecret = _configuration["Jwt:Key"]
                ?? throw new InvalidOperationException("JWT Secret must be configured in appsettings.json");

            // Vérifier la longueur minimale du secret
            if (_jwtSecret.Length < 32)
                throw new InvalidOperationException("JWT Secret must be at least 32 characters long");

            _jwtExpirationMinutes = Convert.ToInt32(_configuration["Jwt:ExpirationMinutes"] ?? "60");
            _refreshTokenExpirationDays = Convert.ToInt32(_configuration["Jwt:RefreshTokenExpirationDays"] ?? "7");
            _cryptoService = cryptoService;
        }

        /// <summary>
        /// Authentifie un utilisateur
        /// </summary>
        public async Task<ApiResponse<LoginResponseDto>> LoginAsync(LoginRequestDto dto, string? ipAddress)
            {
                try
                {
                    // Validation des entrées
                    if (string.IsNullOrWhiteSpace(dto.Username))
                        return ApiResponse<LoginResponseDto>.ErrorResponse("Username is required", 400);

                   

                    // Rechercher l'utilisateur
                    var user = await _unitOfWork.Users.GetByUsernameOrEmailAsync(dto.Username);

                    if (user == null)
                    {
                        // Log tentative échouée sans révéler si l'utilisateur existe
                       
                        return ApiResponse<LoginResponseDto>.ErrorResponse("Invalid username or password", 401);
                    }

                  

                    // Vérifier le mot de passe
                   

                    // Vérifier si le compte est actif
                    if (!user.IsActive)
                    {
                        return ApiResponse<LoginResponseDto>.ErrorResponse("Account is inactive", 403);
                    }

                    // Réinitialiser les tentatives échouées
                  
                    // Générer les tokens
                    var accessToken = GenerateJwtToken(user);
                    var refreshToken = GenerateRefreshToken();

                    // Sauvegarder le refresh token
                    user.RefreshToken = refreshToken;
                

                    _unitOfWork.Users.Update(user);
                    await _unitOfWork.SaveChangesAsync();

                    // Log connexion réussie
                   
                    // Créer la réponse
                    var loginResponse = new LoginResponseDto
                    {
                        UserId = user.Id,
                        Username = user.Username,
                        
                        FirstName = user.FirstName,
                        LastName = user.LastName,
                       
                        AccessToken = accessToken,
                        RefreshToken = refreshToken,
                        ExpiresIn = _jwtExpirationMinutes * 60
                    };

                    return ApiResponse<LoginResponseDto>.SuccessResponse(
                        loginResponse,
                        "Login successful");
                }
                catch (Exception ex)
                {
                    // Logger l'exception (à implémenter)
                    return ApiResponse<LoginResponseDto>.ErrorResponse(
                        "An error occurred during login", 500);
                }
            }

        /// <summary>
        /// Inscrit un nouvel utilisateur
        /// </summary>
        public async Task<ApiResponse<UserResponseDto>> RegisterAsync(RegisterRequestDto dto)
        {
            Console.WriteLine("=== REGISTRATION STARTED ===");
            Console.WriteLine($"Username: {dto?.Username}");
            Console.WriteLine($"Email: {dto?.Email}");

            try
            {
                if (dto == null)
                {
                    Console.WriteLine("ERROR: DTO is null");
                    return ApiResponse<UserResponseDto>.ErrorResponse("Invalid registration data", 400);
                }

                // Vérifications d'unicité
                Console.WriteLine("Checking username uniqueness...");
                if (await _unitOfWork.Users.UsernameExistsAsync(dto.Username))
                {
                    Console.WriteLine("ERROR: Username already exists");
                    return ApiResponse<UserResponseDto>.ErrorResponse("Username already exists", 400);
                }

                Console.WriteLine("Checking email uniqueness...");
                if (await _unitOfWork.Users.EmailExistsAsync(dto.Email))
                {
                    Console.WriteLine("ERROR: Email already exists");
                    return ApiResponse<UserResponseDto>.ErrorResponse("Email already exists", 400);
                }

                if (!string.IsNullOrEmpty(dto.PhoneNumber))
                {
                    Console.WriteLine("Checking phone uniqueness...");
                    if (await _unitOfWork.Users.PhoneNumberExistsAsync(dto.PhoneNumber))
                    {
                        Console.WriteLine("ERROR: Phone number already exists");
                        return ApiResponse<UserResponseDto>.ErrorResponse("Phone number already exists", 400);
                    }
                }

                Console.WriteLine("Starting database transaction...");
                await _unitOfWork.BeginTransactionAsync();

                try
                {
                    // 1. Créer l'utilisateur
                    Console.WriteLine("Creating user entity...");
                    var user = _mapper.Map<User>(dto);
                    user.PasswordHash = PasswordHelper.HashPassword(dto.Password);

                    Console.WriteLine($"User created with ID: {user.Id}");
                    Console.WriteLine("Adding user to database...");
                    await _unitOfWork.Users.AddAsync(user);

                    // 2. Générer les clés cryptographiques
                    Console.WriteLine("Generating identity key pair...");
                    var identityKeyPair = _cryptoService.GenerateIdentityKeyPair();
                    Console.WriteLine("Generating signed pre key pair...");
                    var signedPreKeyPair = _cryptoService.GenerateSignedPreKeyPair();
                    Console.WriteLine("Signing data...");
                    var signature = _cryptoService.SignData(
                        identityKeyPair.PrivateKey,
                        signedPreKeyPair.PublicKey
                    );

                    // 3. Créer le PreKeyBundle
                    Console.WriteLine("Creating PreKeyBundle...");
                    var bundle = new PreKeyBundle
                    {
                        Id = Guid.NewGuid(),
                        UserId = user.Id,
                        CreatedAt = DateTime.UtcNow,
                        ExpiresAt = DateTime.UtcNow.AddDays(30),
                        IsActive = true
                    };

                    await _unitOfWork.PreKeyBundles.AddAsync(bundle);

                    // 4. Stocker les clés dans l'utilisateur
                    Console.WriteLine("Storing cryptographic keys in user...");
                    user.IdentityKeyPublic = _cryptoService.KeyToString(identityKeyPair.PublicKey);
                    user.SignedPreKeyPublic = _cryptoService.KeyToString(signedPreKeyPair.PublicKey);
                    user.SignedPreKeySignature = _cryptoService.KeyToString(signature);
                    user.SignedPreKeyId = signedPreKeyPair.KeyId;

                    // 5. Générer les OneTimePreKeys
                    Console.WriteLine("Generating OneTimePreKeys...");
                    var oneTimeKeyPairs = _cryptoService.GenerateOneTimePreKeys(10); // Réduit à 10 pour le test
                    Console.WriteLine($"Generated {oneTimeKeyPairs.Count} one-time keys");

                    foreach (var keyPair in oneTimeKeyPairs)
                    {
                        var oneTimePreKey = new OneTimePreKey
                        {
                            Id = Guid.NewGuid(),
                            PreKeyBundleId = bundle.Id,
                            PublicKey = _cryptoService.KeyToString(keyPair.PublicKey),
                            IsUsed = false,
                            CreatedAt = DateTime.UtcNow
                        };
                        await _unitOfWork.OneTimePreKeys.AddAsync(oneTimePreKey);
                    }

                    Console.WriteLine("Saving all changes to database...");
                    await _unitOfWork.SaveChangesAsync();
                    Console.WriteLine("Changes saved successfully");

                    Console.WriteLine("Committing transaction...");
                    await _unitOfWork.CommitTransactionAsync();
                    Console.WriteLine("Transaction committed");

                    Console.WriteLine("Registration successful! Reloading user with relations...");
                    var createdUser = await _unitOfWork.Users.GetWithPreKeyBundlesAsync(user.Id);
                    var userDto = _mapper.Map<UserResponseDto>(createdUser);

                    return ApiResponse<UserResponseDto>.CreatedResponse(
                        userDto,
                        "User registered successfully with cryptographic keys");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"=== TRANSACTION ERROR ===");
                    Console.WriteLine($"Error Type: {ex.GetType().Name}");
                    Console.WriteLine($"Error Message: {ex.Message}");
                    Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                    if (ex.InnerException != null)
                    {
                        Console.WriteLine($"Inner Exception: {ex.InnerException.Message}");
                        Console.WriteLine($"Inner Stack: {ex.InnerException.StackTrace}");
                    }

                    Console.WriteLine("Rolling back transaction...");
                    await _unitOfWork.RollbackTransactionAsync();
                    Console.WriteLine("Transaction rolled back");

                    return ApiResponse<UserResponseDto>.ErrorResponse(
                        "An error occurred during user registration : " + ex.Message, 500);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"=== GENERAL ERROR ===");
                Console.WriteLine($"Error Type: {ex.GetType().Name}");
                Console.WriteLine($"Error Message: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Inner Exception: {ex.InnerException.Message}");
                }

                return ApiResponse<UserResponseDto>.ErrorResponse(
                    "An unexpected error occurred", 500);
            }
            finally
            {
                Console.WriteLine("=== REGISTRATION PROCESS COMPLETED ===");
            }
        }


        /// <summary>
        /// Rafraîchit le token d'accès
        /// </summary>
        public async Task<ApiResponse<LoginResponseDto>> RefreshTokenAsync(string refreshToken, string? ipAddress)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(refreshToken))
                    {
                        return ApiResponse<LoginResponseDto>.ErrorResponse(
                            "Refresh token is required", 400);
                    }

                    // Rechercher l'utilisateur avec ce refresh token
                    var user = await _unitOfWork.Users.FirstOrDefaultAsync(
                        u => u.RefreshToken == refreshToken &&
                            
                             u.IsActive);

                    if (user == null)
                    {
                       
                        return ApiResponse<LoginResponseDto>.ErrorResponse(
                            "Invalid or expired refresh token", 401);
                    }

                    // Générer de nouveaux tokens
                    var newAccessToken = GenerateJwtToken(user);
                    var newRefreshToken = GenerateRefreshToken();

                    // Mettre à jour le refresh token
                    user.RefreshToken = newRefreshToken;
                   

                    _unitOfWork.Users.Update(user);
                    await _unitOfWork.SaveChangesAsync();

                    var loginResponse = new LoginResponseDto
                    {
                       
                        Username = user.Username,
                       
                        FirstName = user.FirstName,
                        LastName = user.LastName,
                       
                        AccessToken = newAccessToken,
                        RefreshToken = newRefreshToken,
                        ExpiresIn = _jwtExpirationMinutes * 60
                    };

                    return ApiResponse<LoginResponseDto>.SuccessResponse(
                        loginResponse,
                        "Token refreshed successfully");
                }
                catch (Exception ex)
                {
                    return ApiResponse<LoginResponseDto>.ErrorResponse(
                        "An error occurred while refreshing token", 500);
                }
            }

            /// <summary>
            /// Déconnecte un utilisateur
            /// </summary>
            public async Task<ApiResponse<bool>> LogoutAsync(Guid userId)
            {
                try
                {
                    var user = await _unitOfWork.Users.GetByIdAsync(userId);
                    if (user != null)
                    {
                        user.RefreshToken = null;
                       

                        _unitOfWork.Users.Update(user);
                        await _unitOfWork.SaveChangesAsync();

                      
                    }

                    return ApiResponse<bool>.SuccessResponse(true, "Logged out successfully");
                }
                catch (Exception ex)
                {
                    return ApiResponse<bool>.ErrorResponse("Error during logout", 500);
                }
            }

            /// <summary>
            /// Valide un token JWT
            /// </summary>
            public async Task<bool> ValidateTokenAsync(string token)
            {
                try
                {
                    var tokenHandler = new JwtSecurityTokenHandler();
                    var key = Encoding.ASCII.GetBytes(_jwtSecret);

                    tokenHandler.ValidateToken(token, new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(key),
                        ValidateIssuer = false,
                        ValidateAudience = false,
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.Zero
                    }, out SecurityToken validatedToken);

                    return await Task.FromResult(true);
                }
                catch
                {
                    return await Task.FromResult(false);
                }
            }
        public async Task<ApiResponse<bool>> ResetPasswordAsync(string email)
        {
            try
            {
                var user = await _unitOfWork.Users.GetByEmailAsync(email);
                if (user == null)
                {
                    // Ne pas révéler si l'email existe
                    return ApiResponse<bool>.SuccessResponse(
                        true,
                        "If the email exists, a reset link has been sent");
                }

                // Générer un token de réinitialisation
                var resetToken = GeneratePasswordResetToken();
              

                _unitOfWork.Users.Update(user);
                await _unitOfWork.SaveChangesAsync();

                // TODO: Implémenter l'envoi d'email
                // await _emailService.SendPasswordResetEmail(email, resetToken);

               

                return ApiResponse<bool>.SuccessResponse(
                    true,
                    "If the email exists, a reset link has been sent");
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.ErrorResponse("Error processing password reset", 500);
            }
        }

        /// <summary>
        /// Confirme la réinitialisation du mot de passe
        /// </summary>
        public async Task<ApiResponse<bool>> ConfirmPasswordResetAsync(string token, string newPassword)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(newPassword))
                {
                    return ApiResponse<bool>.ErrorResponse("Invalid request", 400);
                }

                var user = await _unitOfWork.Users.FirstOrDefaultAsync(
                    u => u.PasswordHash == token );

                if (user == null)
                {
                    return ApiResponse<bool>.ErrorResponse(
                        "Invalid or expired reset token", 400);
                }

                // Vérifier la force du nouveau mot de passe
                if (!PasswordHelper.IsPasswordStrong(newPassword))
                {
                    return ApiResponse<bool>.ErrorResponse(
                        "Password must contain at least 8 characters, including uppercase, lowercase, number and special character",
                        400);
                }

                // Mettre à jour le mot de passe
                user.PasswordHash = PasswordHelper.HashPassword(newPassword);
                

                _unitOfWork.Users.Update(user);
                await _unitOfWork.SaveChangesAsync();

               
                return ApiResponse<bool>.SuccessResponse(
                    true,
                    "Password has been reset successfully");
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.ErrorResponse("Error resetting password", 500);
            }
        }
        /// <summary>
        /// Réinitialise le mot de passe (envoie un token par email)
        /// </summary>


        /// <summary>
        /// Confirme la réinitialisation du mot de passe
        /// </summary>


        #region Private Methods

        /// <summary>
        /// Génère un token JWT
        /// </summary>
        private string GenerateJwtToken(User user)
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.ASCII.GetBytes(_jwtSecret);

                var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
               
                new Claim("FirstName", user.FirstName ?? ""),
                new Claim("LastName", user.LastName ?? ""),
                new Claim("jti", Guid.NewGuid().ToString()),
                new Claim("iat", new DateTimeOffset(DateTime.UtcNow).ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64)
            };

                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(claims),
                    Expires = DateTime.UtcNow.AddMinutes(_jwtExpirationMinutes),
                    SigningCredentials = new SigningCredentials(
                        new SymmetricSecurityKey(key),
                        SecurityAlgorithms.HmacSha256Signature),
                    Issuer = _configuration["Jwt:Issuer"],
                    Audience = _configuration["Jwt:Audience"]
                };

                var token = tokenHandler.CreateToken(tokenDescriptor);
                return tokenHandler.WriteToken(token);
            }

            /// <summary>
            /// Génère un refresh token
            /// </summary>
            private string GenerateRefreshToken()
            {
                var randomNumber = new byte[64];
                using var rng = RandomNumberGenerator.Create();
                rng.GetBytes(randomNumber);
                return Convert.ToBase64String(randomNumber);
            }

            /// <summary>
            /// Génère un token de réinitialisation de mot de passe
            /// </summary>
            private string GeneratePasswordResetToken()
            {
                var randomNumber = new byte[32];
                using var rng = RandomNumberGenerator.Create();
                rng.GetBytes(randomNumber);
                return Convert.ToBase64String(randomNumber)
                    .Replace("+", "-")
                    .Replace("/", "_")
                    .TrimEnd('=');
            }

            /// <summary>
            /// Valide le format d'un email
            /// </summary>
            private bool IsValidEmail(string email)
            {
                if (string.IsNullOrWhiteSpace(email))
                    return false;

                try
                {
                    var addr = new System.Net.Mail.MailAddress(email);
                    return addr.Address == email;
                }
                catch
                {
                    return false;
                }
            }

            /// <summary>
            /// Valide le format d'un username
            /// </summary>
            private bool IsValidUsername(string username)
            {
                if (string.IsNullOrWhiteSpace(username))
                    return false;

                if (username.Length < 3 || username.Length > 50)
                    return false;

                return System.Text.RegularExpressions.Regex.IsMatch(username, @"^[a-zA-Z0-9_]+$");
            }

            /// <summary>
            /// Log une tentative de connexion échouée
            /// </summary>
           
            #endregion
        }
    
}
