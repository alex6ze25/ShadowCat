using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShadowCat.Core.DTOs.Responses
{
    public class TwoFactorSetupDto
    {
        public string SessionId { get; set; } = string.Empty;
        public string DeviceName { get; set; } = string.Empty;
        public string IpAddress { get; set; } = string.Empty;
        public DateTime LoginTime { get; set; }
        public DateTime LastActivityTime { get; set; }
        public bool IsCurrent { get; set; }
    }
}
