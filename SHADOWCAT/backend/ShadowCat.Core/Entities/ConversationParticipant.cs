using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShadowCat.Core.Entities
{
    public class ConversationParticipant
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid ConversationId { get; set; }

        [Required]
        public Guid UserId { get; set; }

        [Required]
        public DateTime JoinedAt { get; set; }

        public DateTime? LeftAt { get; set; }

        [Required]
        public bool IsAdmin { get; set; } = false;

        [Required]
        public bool IsMuted { get; set; } = false;

        public DateTime? LastReadAt { get; set; }

        [Required]
        public int UnreadCount { get; set; } = 0;

        // Navigation properties
        public virtual Conversation Conversation { get; set; } = null!;
        public virtual User User { get; set; } = null!;
    }
}
