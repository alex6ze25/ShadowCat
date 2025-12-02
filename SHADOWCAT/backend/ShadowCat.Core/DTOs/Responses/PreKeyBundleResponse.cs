using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShadowCat.Core.DTOs.Responses
{
    public class PreKeyBundleResponse
    {
        public Guid UserId { get; set; }
        public string IdentityKeyPublic { get; set; } = string.Empty;
        public string SignedPreKeyPublic { get; set; } = string.Empty;
        public string SignedPreKeySignature { get; set; } = string.Empty;
        public int SignedPreKeyId { get; set; }
        public List<OneTimePreKeyResponse> OneTimePreKeys { get; set; } = new();
    }
}
