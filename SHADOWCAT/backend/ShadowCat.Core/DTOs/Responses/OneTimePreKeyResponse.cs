using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShadowCat.Core.DTOs.Responses
{
    public class OneTimePreKeyResponse
    {
        public Guid KeyId { get; set; }
        public string PublicKey { get; set; } = string.Empty;
    }
}
