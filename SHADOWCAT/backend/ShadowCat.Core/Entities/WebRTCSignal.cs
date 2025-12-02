using ShadowCat.Core.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShadowCat.Core.Entities
{
    public class WebRTCSignal
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid SenderId { get; set; }

        [Required]
        public Guid ReceiverId { get; set; }

        [Required]
        public SignalType Type { get; set; }

        [Required]
        public string Payload { get; set; } = string.Empty;  // JSON chiffré

        [Required]
        public DateTime CreatedAt { get; set; }

        [Required]
        public bool IsProcessed { get; set; } = false;

        // Navigation properties
        public virtual User Sender { get; set; } = null!;
        public virtual User Receiver { get; set; } = null!;
    }
}
