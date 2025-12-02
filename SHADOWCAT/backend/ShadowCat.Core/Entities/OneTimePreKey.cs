using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShadowCat.Core.Entities
{
   public class OneTimePreKey
    {
       
            public Guid Id { get; set; }
            public Guid PreKeyBundleId { get; set; }
           
            public virtual PreKeyBundle PreKeyBundle { get; set; } = null!;
            public string PublicKey { get; set; } = "";   // X25519 pub (base64)
                    // optional (index, device)
            public bool IsUsed { get; set; } = false;
        public DateTime? UsedAt { get; set; }
        public DateTime CreatedAt { get; set; }
      
        

    }
}
