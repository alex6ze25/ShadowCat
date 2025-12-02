using ShadowCat.Core.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShadowCat.Core.Entities
{
    public class Message
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid ConversationId { get; set; }

        [Required]
        public Guid SenderId { get; set; }

        public Guid? RecipientId { get; set; }  // Optionnel : pour 1-1 direct

        // Champs pour le chiffrement AES-GCM
        [Required]
        public string EncryptedContent { get; set; } = string.Empty;  // Base64

        [Required]
        public string InitializationVector { get; set; } = string.Empty;  // IV pour AES

        [Required]
        public string AuthTag { get; set; } = string.Empty;  // Tag d'authentification

        [Required]
        public int RatchetStep { get; set; }  // Étape du Double Ratchet

        [Required]
        public DateTime SentAt { get; set; }

        public DateTime? DeliveredAt { get; set; }

        public DateTime? ReadAt { get; set; }

        [Required]
        public MessageStatus Status { get; set; } = MessageStatus.Sent;

        [Required]
        public MessageType Type { get; set; } = MessageType.Text;

        // Navigation properties
        public virtual Conversation Conversation { get; set; } = null!;
        public virtual User Sender { get; set; } = null!;
        public virtual User? Recipient { get; set; }
    }
}
