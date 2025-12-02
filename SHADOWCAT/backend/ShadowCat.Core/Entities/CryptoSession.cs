using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShadowCat.Core.Entities
{
    public class CryptoSession
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid User1Id { get; set; }  // L'initiateur

        [Required]
        public Guid User2Id { get; set; }  // L'autre participant

        // Clés dérivées (stockées chiffrées ou en hash)
        [Required]
        public string RootKeyHash { get; set; } = string.Empty;  // SHA256 de la root key

        [Required]
        public string ChainKeySenderHash { get; set; } = string.Empty;  // État du ratchet

        [Required]
        public string ChainKeyReceiverHash { get; set; } = string.Empty;

        [Required]
        public int SendingRatchetStep { get; set; } = 0;

        [Required]
        public int ReceivingRatchetStep { get; set; } = 0;

        [Required]
        public DateTime EstablishedAt { get; set; }

        public DateTime LastUsedAt { get; set; }

        [Required]
        public bool IsActive { get; set; } = true;

        // Navigation properties
        public virtual User User1 { get; set; } = null!;
        public virtual User User2 { get; set; } = null!;
    }
}
