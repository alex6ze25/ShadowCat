using ShadowCat.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShadowCat.Core.Interfaces.Repositories
{
    public interface IOneTimePreKeyRepository : IGenericRepository<OneTimePreKey, Guid>
    {
        // Méthodes de recherche spécifiques
        Task<IEnumerable<OneTimePreKey>> GetByBundleIdAsync(Guid bundleId);
        Task<OneTimePreKey?> GetAvailableKeyAsync(Guid bundleId);
        Task<IEnumerable<OneTimePreKey>> GetAvailableKeysAsync(Guid bundleId, int count);
        Task<int> GetAvailableKeysCountAsync(Guid bundleId);
        Task<int> GetUsedKeysCountAsync(Guid bundleId);

        // Méthodes métier spécifiques
        Task MarkAsUsedAsync(Guid keyId);
        Task<int> AddBatchAsync(IEnumerable<OneTimePreKey> keys);
        Task<int> DeleteOldUsedKeysAsync(int olderThanDays);
        Task<bool> HasEnoughAvailableKeysAsync(Guid bundleId, int minimumCount);

        /// <summary>
        /// Récupère les statistiques d'utilisation des clés pour un bundle
        /// </summary>
        Task<(int total, int available, int used)> GetKeyStatsAsync(Guid bundleId);
    }
}