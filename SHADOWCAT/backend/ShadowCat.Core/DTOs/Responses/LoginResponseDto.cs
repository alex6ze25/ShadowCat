using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShadowCat.Core.DTOs.Responses
{
    public class LoginResponseDto
    {
        /// <summary>
        /// ID de l'utilisateur connecté
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// Nom d'utilisateur
        /// </summary>
        public string Username { get; set; } = string.Empty;

        /// <summary>
        /// Email de l'utilisateur
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Prénom de l'utilisateur
        /// </summary>
        public string? FirstName { get; set; }

        /// <summary>
        /// Nom de famille de l'utilisateur
        /// </summary>
        public string? LastName { get; set; }

        /// <summary>
        /// Token JWT d'accès
        /// </summary>
        public string AccessToken { get; set; } = string.Empty;

        /// <summary>
        /// Refresh token pour renouveler l'accès
        /// </summary>
        public string RefreshToken { get; set; } = string.Empty;

        /// <summary>
        /// Date et heure d'expiration du token d'accès
        /// </summary>
        public DateTime ExpiresAt { get; set; }

        /// <summary>
        /// Durée de validité du token en secondes
        /// </summary>
        public int ExpiresIn { get; set; }

        /// <summary>
        /// Indique si l'email de l'utilisateur est confirmé
        /// </summary>
        public bool EmailConfirmed { get; set; }

        /// <summary>
        /// Indique si l'authentification à deux facteurs est activée
        /// </summary>
        public bool TwoFactorEnabled { get; set; }

        /// <summary>
        /// Date de la dernière connexion
        /// </summary>
        public DateTime? LastLoginAt { get; set; }
    }
}