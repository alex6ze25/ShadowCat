using ShadowCat.Core.DTOs.Requests;
using ShadowCat.Core.DTOs.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Core.DTOs.Response;

namespace ShadowCat.Core.Interfaces.Services
{
   public interface IAuthService
    {

        /// <summary>
        /// Authentifie un utilisateur
        /// </summary>
        Task<ApiResponse<LoginResponseDto>> LoginAsync(LoginRequestDto dto, string? ipAddress);

        /// <summary>
        /// Inscrit un nouvel utilisateur
        /// </summary>
        Task<ApiResponse<UserResponseDto>> RegisterAsync(RegisterRequestDto dto);

        /// <summary>
        /// Rafraîchit le token d'accès
        /// </summary>
        Task<ApiResponse<LoginResponseDto>> RefreshTokenAsync(string refreshToken, string? ipAddress);

        /// <summary>
        /// Déconnecte un utilisateur
        /// </summary>
        

        /// <summary>
        /// Valide un token
        /// </summary>
        Task<bool> ValidateTokenAsync(string token);

        /// <summary>
        /// Réinitialise le mot de passe
        /// </summary>
        Task<ApiResponse<bool>> ResetPasswordAsync(string email);

        /// <summary>
        /// Confirme la réinitialisation du mot de passe
        /// </summary>
        Task<ApiResponse<bool>> ConfirmPasswordResetAsync(string token, string newPassword);
    
    }
}
