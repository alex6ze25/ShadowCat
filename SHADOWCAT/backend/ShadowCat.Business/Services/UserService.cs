using AutoMapper;
using ShadowCat.Core.DTOs.Requests;
using ShadowCat.Core.DTOs.Responses;
using ShadowCat.Core.Entities;
using ShadowCat.Core.Interfaces.Services;
using ShadowCat.Core.Interfaces.Repositories;
using ShadowCat.Business.Helpers;
using System;
using System.Linq;
using System.Threading.Tasks;
using UserManagement.Core.DTOs.Response;

namespace ShadowCat.Business.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICryptoService _cryptoService;

        public UserService(IUnitOfWork unitOfWork, IMapper mapper, ICryptoService cryptoService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _cryptoService = cryptoService;
        }

       
        public async Task<ApiResponse<PreKeyBundle>> CreateBundleAsync(
            Guid userId,
            string identityKeyPublic,
            string signedPreKeyPublic,
            string signedPreKeySignature,
            int signedPreKeyId,
            DateTime expiresAt)
        {
            try
            {
                var user = await _unitOfWork.Users.GetByIdAsync(userId);
                if (user == null)
                    return ApiResponse<PreKeyBundle>.NotFoundResponse("User not found");

                // Vérifier la signature
                var identityKey = _cryptoService.StringToKey(identityKeyPublic);
                var signedPreKey = _cryptoService.StringToKey(signedPreKeyPublic);
                var signature = _cryptoService.StringToKey(signedPreKeySignature);

                if (!_cryptoService.VerifySignature(identityKey, signedPreKey, signature))
                    return ApiResponse<PreKeyBundle>.ErrorResponse("Invalid signature", 400);

                await _unitOfWork.BeginTransactionAsync();

                try
                {
                    // Désactiver les anciens bundles
                    await _unitOfWork.PreKeyBundles.DeactivateOldBundlesAsync(userId);

                    // Créer le nouveau bundle
                    var bundle = new PreKeyBundle
                    {
                        Id = Guid.NewGuid(),
                        UserId = userId,
                        CreatedAt = DateTime.UtcNow,
                        ExpiresAt = expiresAt,
                        IsActive = true
                    };

                    await _unitOfWork.PreKeyBundles.AddAsync(bundle);

                    // Mettre à jour les clés de l'utilisateur
                    user.IdentityKeyPublic = identityKeyPublic;
                    user.SignedPreKeyPublic = signedPreKeyPublic;
                    user.SignedPreKeySignature = signedPreKeySignature;
                    user.SignedPreKeyId = signedPreKeyId;

                    // Générer de nouvelles OneTimePreKeys
                    var oneTimeKeyPairs = _cryptoService.GenerateOneTimePreKeys(50);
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

                    await _unitOfWork.SaveChangesAsync();
                    await _unitOfWork.CommitTransactionAsync();

                    return ApiResponse<PreKeyBundle>.SuccessResponse(bundle, "PreKeyBundle created successfully");
                }
                catch (Exception ex)
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    // Log l'exception ici
                    return ApiResponse<PreKeyBundle>.ErrorResponse("An error occurred while creating PreKeyBundle", 500);
                }
            }
            catch (Exception ex)
            {
                // Log l'exception ici
                return ApiResponse<PreKeyBundle>.ErrorResponse("An unexpected error occurred", 500);
            }
        }

        public async Task<ApiResponse<UserResponseDto>> GetByIdAsync(Guid userId)
        {
            try
            {
                if (userId == Guid.Empty)
                    return ApiResponse<UserResponseDto>.ErrorResponse("Invalid user ID", 400);

                var user = await _unitOfWork.Users.GetWithPreKeyBundlesAsync(userId);
                if (user == null)
                    return ApiResponse<UserResponseDto>.NotFoundResponse("User not found");

                var userDto = _mapper.Map<UserResponseDto>(user);
                return ApiResponse<UserResponseDto>.SuccessResponse(userDto, "User retrieved successfully");
            }
            catch (Exception ex)
            {
                // Log l'exception ici
                return ApiResponse<UserResponseDto>.ErrorResponse("An error occurred while retrieving user", 500);
            }
        }

        public async Task<bool> UsernameExistsAsync(string username)
        {
            return await _unitOfWork.Users.UsernameExistsAsync(username);
        }

        public async Task<bool> PhoneNumberExistsAsync(string phoneNumber)
        {
            return await _unitOfWork.Users.PhoneNumberExistsAsync(phoneNumber);
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _unitOfWork.Users.EmailExistsAsync(email);
        }

        public async Task<ApiResponse<bool>> UpdateLastSeenAsync(Guid userId)
        {
            try
            {
                await _unitOfWork.Users.UpdateLastSeenAsync(userId);
                return ApiResponse<bool>.SuccessResponse(true, "Last seen updated successfully");
            }
            catch (Exception ex)
            {
                // Log l'exception ici
                return ApiResponse<bool>.ErrorResponse("Error updating last seen", 500);
            }
        }

        public async Task<ApiResponse<bool>> SetOnlineStatusAsync(Guid userId, bool isOnline)
        {
            try
            {
                await _unitOfWork.Users.SetOnlineStatusAsync(userId, isOnline);
                return ApiResponse<bool>.SuccessResponse(true,
                    isOnline ? "User is now online" : "User is now offline");
            }
            catch (Exception ex)
            {
                // Log l'exception ici
                return ApiResponse<bool>.ErrorResponse("Error updating online status", 500);
            }
        }

        public async Task<ApiResponse<PreKeyBundleResponse>> GetUserBundleAsync(Guid userId)
        {
            try
            {
                var user = await _unitOfWork.Users.GetWithPreKeyBundlesAsync(userId);
                if (user == null)
                    return ApiResponse<PreKeyBundleResponse>.NotFoundResponse("User not found");

                var activeBundle = user.PreKeyBundles.FirstOrDefault(b => b.IsActive);
                if (activeBundle == null)
                    return ApiResponse<PreKeyBundleResponse>.NotFoundResponse("No active bundle found");

                // Utiliser AutoMapper pour le mapping
                var response = _mapper.Map<PreKeyBundleResponse>(activeBundle);
                return ApiResponse<PreKeyBundleResponse>.SuccessResponse(response, "Bundle retrieved successfully");
            }
            catch (Exception ex)
            {
                // Log l'exception ici
                return ApiResponse<PreKeyBundleResponse>.ErrorResponse("Error retrieving bundle", 500);
            }
        }
    }
}