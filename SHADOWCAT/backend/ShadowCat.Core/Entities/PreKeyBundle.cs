using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShadowCat.Core.Entities
{
    /// <summary>
    /// Bundle de clés publiques publié par un utilisateur
    /// Permet à d'autres utilisateurs d'initier une conversation sécurisée
    /// </summary>
    public class PreKeyBundle
    {
        /// <summary>
        /// Identifiant unique du bundle
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Propriétaire du bundle
        /// </summary>
        public Guid UserId { get; set; }

       
        /// <summary>
        /// Date de création du bundle
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Date d'expiration du bundle
        /// Les bundles doivent être renouvelés périodiquement (ex: tous les 30 jours)
        /// </summary>
        public DateTime ExpiresAt { get; set; }

        /// <summary>
        /// Le bundle est-il actif ?
        /// Un utilisateur peut avoir plusieurs bundles (rotation)
        /// </summary>
        public bool IsActive { get; set; } = true;

        // Navigation properties
        /// <summary>
        /// Utilisateur propriétaire
        /// </summary>
        public User User { get; set; } = null!;

        /// <summary>
        /// Clés à usage unique associées à ce bundle
        /// </summary>
        public virtual  ICollection<OneTimePreKey> OneTimePreKeys { get; set; } = new List<OneTimePreKey>();
    }
}
