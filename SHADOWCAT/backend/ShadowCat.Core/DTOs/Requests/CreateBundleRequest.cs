using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShadowCat.Core.DTOs.Requests
{
    public class CreateBundleRequest
    {
        public string IdentityKeyPublic { get; set; } = string.Empty;
        public string SignedPreKeyPublic { get; set; } = string.Empty;
        public string SignedPreKeySignature { get; set; } = string.Empty;
        public int SignedPreKeyId { get; set; }
        public DateTime ExpiresAt { get; set; }
    }
}
