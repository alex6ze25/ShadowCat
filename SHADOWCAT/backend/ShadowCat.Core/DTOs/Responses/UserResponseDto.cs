using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShadowCat.Core.DTOs.Responses
{
    public class UserResponseDto
    {
        /// <summary>
        /// ID unique de l'utilisateur
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Nom d'utilisateur
        /// </summary>
        public string Username { get; set; } = string.Empty;

        /// <summary>
        /// Prénom
        /// </summary>
        public string FirstName { get; set; } = string.Empty;

        /// <summary>
        /// Nom de famille
        /// </summary>
        public string LastName { get; set; } = string.Empty;

        /// <summary>
        /// Numéro de téléphone
        /// </summary>
        public string PhoneNumber { get; set; } = string.Empty;

        /// <summary>
        /// Statut du compte (actif/inactif)
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Date de création du compte
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Date de dernière connexion
        /// </summary>
        public DateTime? LastLoginAt { get; set; }


        /// <summary>
        /// Date de dernière mise à jour
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Email vérifié
        /// </summary>
        public bool EmailVerified { get; set; }

        /// <summary>
        /// Authentification à deux facteurs activée
        /// </summary>
        public bool TwoFactorEnabled { get; set; }

        /// <summary>
        /// Statut personnalisé
        /// </summary>
        public string Status { get; set; } = string.Empty;

    }

    /// <summary>
    /// DTO pour les statistiques utilisateur
    /// </summary>
    public class UserStatsDto
    {
        public int TotalLogins { get; set; }
        public int TotalActions { get; set; }
        public DateTime? LastActivityAt { get; set; }
    }
}
