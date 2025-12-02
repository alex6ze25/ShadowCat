using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShadowCat.Core.Entities
{
    /// <summary>
    /// Représente un utilisateur de l'application ShadowCat
    /// </summary>
    public class User
    {
        /// <summary>
        /// Identifiant unique de l'utilisateur (Guid pour cohérence)
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Nom d'utilisateur unique
        /// </summary>
        [Required]
        [StringLength(50)]
        public string Username { get; set; } = string.Empty;

        /// <summary>
        /// Adresse email unique
        /// </summary>
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [StringLength(50)]
        public string? FirstName { get; set; }

        /// <summary>
        /// Nom de famille de l'utilisateur
        /// </summary>
        [StringLength(50)]
        public string? LastName { get; set; }

        /// <summary>
        /// Numéro de téléphone
        /// </summary>
        [StringLength(20)]
        public string? PhoneNumber { get; set; }

        /// <summary>
        /// Hash du mot de passe (Argon2 ou BCrypt)
        /// </summary>
        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        /// <summary>
        /// Date de création du compte
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Dernière connexion
        /// </summary>
        public DateTime LastSeen { get; set; }

        /// <summary>
        /// Statut en ligne
        /// </summary>
        public bool IsOnline { get; set; }

        /// <summary>
        /// Numéro vérifié ?
        /// </summary>
        public bool IsPhoneVerified { get; set; }

        /// <summary>
        /// Email vérifié ?
        /// </summary>
        public bool IsEmailVerified { get; set; }

        /// <summary>
        /// Compte actif ?
        /// </summary>
        public bool IsActive { get; set; } = true;

        public string Status { get; set; } = "";

        public string? RefreshToken { get; set; }

        /// <summary>
        /// Date d'expiration du refresh token
        /// </summary>
        public DateTime? RefreshTokenExpiryTime { get; set; }

        /// <summary>
        /// Clé d'identité publique (Ed25519)
        /// Utilisée pour vérifier les signatures
        /// Format: Base64
        /// </summary>
        public string IdentityKeyPublic { get; set; } = string.Empty;

        /// <summary>
        /// Clé pré-signée publique (X25519)
        /// Utilisée pour l'échange Diffie-Hellman
        /// Format: Base64
        /// </summary>
        public string SignedPreKeyPublic { get; set; } = string.Empty;

        /// <summary>
        /// Signature de la SignedPreKey par l'IdentityKey
        /// Prouve que la SignedPreKey appartient bien à cet utilisateur
        /// Format: Base64
        /// </summary>
        public string SignedPreKeySignature { get; set; } = string.Empty;

        /// <summary>
        /// Identifiant numérique de la SignedPreKey
        /// Permet de tracker quelle clé est utilisée
        /// </summary>
        public int SignedPreKeyId { get; set; }

        // Navigation properties
        /// <summary>
        /// Bundles de clés publiques de cet utilisateur
        /// </summary>
        public virtual ICollection<PreKeyBundle> PreKeyBundles { get; set; } = new List<PreKeyBundle>();

    }
}