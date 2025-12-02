using ShadowCat.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShadowCat.Core.Interfaces.Services
{
    /// <summary>
    /// Service responsable des clés à usage unique associées à un PreKeyBundle.
    /// </summary>
    public interface IOneTimePreKeyService
    {
        /// <summary>
        /// Ajoute une liste de One-Time PreKeys à un bundle.
        /// </summary>
        Task AddOneTimeKeysAsync(Guid preKeyBundleId, IEnumerable<OneTimePreKey> keys);

        /// <summary>
        /// Récupère une clé à usage unique encore disponible (non utilisée).
        /// Marque la clé comme utilisée immédiatement.
        /// </summary>
        Task<OneTimePreKey?> ConsumeOneTimeKeyAsync(Guid preKeyBundleId);

        /// <summary>
        /// Récupère toutes les One-Time PreKeys d'un bundle.
        /// </summary>
        Task<IEnumerable<OneTimePreKey>> GetKeysAsync(Guid preKeyBundleId);
    }
}
