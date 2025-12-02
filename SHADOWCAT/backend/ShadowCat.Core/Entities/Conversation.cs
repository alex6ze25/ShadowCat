using ShadowCat.Core.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShadowCat.Core.Entities
{
    public class Conversation
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public ConversationType Type { get; set; }

        [StringLength(100)]
        public string? Name { get; set; }  // Pour les groupes

        [StringLength(500)]
        public string? AvatarUrl { get; set; }

        [Required]
        public Guid CreatedById { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; }

        public DateTime? LastMessageAt { get; set; }

        [Required]
        public bool IsActive { get; set; } = true;

        // Navigation properties
        public virtual User CreatedBy { get; set; } = null!;
        public virtual ICollection<ConversationParticipant> Participants { get; set; } = new List<ConversationParticipant>();
        public virtual ICollection<Message> Messages { get; set; } = new List<Message>();
    }
}
