using ShadowCat.Core.DTOs.Requests;
using ShadowCat.Core.DTOs.Responses;
using ShadowCat.Core.Entities;
using System;
using System.Threading.Tasks;
using UserManagement.Core.DTOs.Response;

namespace ShadowCat.Core.Interfaces.Services
{
    /// <summary>
    /// Service responsable de la gestion des utilisateurs,
    /// notamment l'inscription complète avec génération des clés.
    /// </summary>
    public interface IUserService
    {
        /// <summary>
        /// Inscription d'un nouvel utilisateur.
        /// Crée également un PreKeyBundle actif avec ses OneTimePreKeys.
        /// </summary>
        

        /// <summary>
        /// Crée un nouveau PreKeyBundle pour un utilisateur.
        /// Généralement appelé automatiquement lors de l'inscription.
        /// </summary>
        Task<ApiResponse<PreKeyBundle>> CreateBundleAsync(
            Guid userId,
            string identityKeyPublic,
            string signedPreKeyPublic,
            string signedPreKeySignature,
            int signedPreKeyId,
            DateTime expiresAt);

        /// <summary>
        /// Récupère un utilisateur par son identifiant unique.
        /// </summary>
        Task<ApiResponse<UserResponseDto>> GetByIdAsync(Guid userId);

        /// <summary>
        /// Vérifie si un nom d'utilisateur existe déjà.
        /// </summary>
        Task<bool> UsernameExistsAsync(string username);

        /// <summary>
        /// Vérifie si un numéro de téléphone existe déjà.
        /// </summary>
        Task<bool> PhoneNumberExistsAsync(string phoneNumber);

        /// <summary>
        /// Met à jour la date de dernière connexion.
        /// </summary>
        Task<ApiResponse<bool>> UpdateLastSeenAsync(Guid userId);

        /// <summary>
        /// Définit le statut en ligne d'un utilisateur.
        /// </summary>
        Task<ApiResponse<bool>> SetOnlineStatusAsync(Guid userId, bool isOnline);

        // Dans IUserService.cs, ajoutez cette méthode :
        Task<ApiResponse<PreKeyBundleResponse>> GetUserBundleAsync(Guid userId);
    }
}