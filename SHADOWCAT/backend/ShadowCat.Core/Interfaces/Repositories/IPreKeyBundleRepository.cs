using ShadowCat.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShadowCat.Core.Interfaces.Repositories
{
    public interface IPreKeyBundleRepository : IGenericRepository<PreKeyBundle, Guid>
    {
        // Méthodes de recherche spécifiques
        Task<IEnumerable<PreKeyBundle>> GetByUserIdAsync(Guid userId);
        Task<PreKeyBundle?> GetActiveByUserIdAsync(Guid userId);
        Task<PreKeyBundle?> GetWithOneTimeKeysAsync(Guid bundleId);
        Task<IEnumerable<PreKeyBundle>> GetExpiredBundlesAsync();
        Task<IEnumerable<PreKeyBundle>> GetBundlesExpiringInDaysAsync(int days);

        // Méthodes métier spécifiques
        Task<int> GetAvailableOneTimeKeysCountAsync(Guid bundleId);
        Task DeactivateOldBundlesAsync(Guid userId);
        Task<int> DeleteExpiredBundlesAsync();
        Task<bool> HasActiveBundleAsync(Guid userId);
    }
}