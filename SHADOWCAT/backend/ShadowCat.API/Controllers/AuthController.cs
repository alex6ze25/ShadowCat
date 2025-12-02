using Microsoft.AspNetCore.Mvc;
using ShadowCat.Core.DTOs.Requests;
using ShadowCat.Core.DTOs.Responses;
using ShadowCat.Core.Interfaces.Services;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ShadowCat.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        /// <summary>
        /// Inscription d'un nouvel utilisateur
        /// POST: api/auth/register
        /// </summary>
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto dto)
        {
            // 1. Validation du modèle
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // 2. Appeler le service d'authentification
            var result = await _authService.RegisterAsync(dto);

            // 3. Retourner la réponse
            if (result.Success)
            {
                return Ok(new
                {
                    success = true,
                    message = "Registration successful",
                    data = result.Data
                });
            }

            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Connexion d'un utilisateur
        /// POST: api/auth/login
        /// </summary>
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto dto)
        {
            // 1. Validation
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // 2. Récupérer l'adresse IP du client
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();

            // 3. Appeler le service
            var result = await _authService.LoginAsync(dto, ipAddress);

            // 4. Retourner la réponse appropriée
            if (result.Success)
            {
                // Optionnel : Stocker le refresh token dans un cookie sécurisé
                if (!string.IsNullOrEmpty(result.Data?.RefreshToken))
                {
                    var cookieOptions = new CookieOptions
                    {
                        HttpOnly = true,
                        Secure = true,
                        SameSite = SameSiteMode.Strict,
                        Expires = DateTime.UtcNow.AddDays(7)
                    };

                    Response.Cookies.Append("refreshToken", result.Data.RefreshToken, cookieOptions);
                }

                return Ok(result);
            }

            // Si échec de connexion
            if (result.StatusCode == 401)
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "Invalid username or password"
                });
            }

            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Déconnexion
        /// POST: api/auth/logout
        /// </summary>
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            // Supprimer le cookie de refresh token
            Response.Cookies.Delete("refreshToken");

            return Ok(new
            {
                success = true,
                message = "Logged out successfully"
            });
        }

        /// <summary>
        /// Rafraîchir le token d'accès
        /// POST: api/auth/refresh
        /// </summary>
        [HttpPost("refresh")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequestDto dto)
        {
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();

            var result = await _authService.RefreshTokenAsync(dto.RefreshToken, ipAddress);

            if (result.Success)
            {
                return Ok(result);
            }

            return Unauthorized(result);
        }
    }

    /// <summary>
    /// DTO pour la requête de refresh token
    /// </summary>
    public class RefreshTokenRequestDto
    {
        public string RefreshToken { get; set; } = string.Empty;
    }
}
