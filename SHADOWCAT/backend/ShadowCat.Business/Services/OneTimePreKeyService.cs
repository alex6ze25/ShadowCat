using ShadowCat.Core.Entities;
using ShadowCat.Core.Interfaces.Repositories;
using ShadowCat.Core.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ShadowCat.Business.Services
{
    public class OneTimePreKeyService : IOneTimePreKeyService
    {
        private readonly IUnitOfWork _unitOfWork;

        public OneTimePreKeyService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task AddOneTimeKeysAsync(Guid preKeyBundleId, IEnumerable<OneTimePreKey> keys)
        {
            try
            {
                if (preKeyBundleId == Guid.Empty || keys == null || !keys.Any())
                    return;

                // Vérifier que le bundle existe
                var bundle = await _unitOfWork.PreKeyBundles.GetByIdAsync(preKeyBundleId);
                if (bundle == null)
                    throw new ArgumentException("PreKeyBundle not found", nameof(preKeyBundleId));

                await _unitOfWork.OneTimePreKeys.AddBatchAsync(keys);
                await _unitOfWork.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                // Log l'exception ici
                throw new ApplicationException("Error adding one-time keys", ex);
            }
        }

        public async Task<OneTimePreKey?> ConsumeOneTimeKeyAsync(Guid preKeyBundleId)
        {
            try
            {
                if (preKeyBundleId == Guid.Empty)
                    return null;

                var availableKey = await _unitOfWork.OneTimePreKeys.GetAvailableKeyAsync(preKeyBundleId);
                if (availableKey == null)
                    return null;

                // Marquer la clé comme utilisée
                await _unitOfWork.OneTimePreKeys.MarkAsUsedAsync(availableKey.Id);
                return availableKey;
            }
            catch (Exception ex)
            {
                // Log l'exception ici
                throw new ApplicationException("Error consuming one-time key", ex);
            }
        }

        public async Task<IEnumerable<OneTimePreKey>> GetKeysAsync(Guid preKeyBundleId)
        {
            try
            {
                if (preKeyBundleId == Guid.Empty)
                    return Enumerable.Empty<OneTimePreKey>();

                return await _unitOfWork.OneTimePreKeys.GetByBundleIdAsync(preKeyBundleId);
            }
            catch (Exception ex)
            {
                // Log l'exception ici
                throw new ApplicationException("Error retrieving one-time keys", ex);
            }
        }

        // Méthodes supplémentaires utiles

        public async Task<IEnumerable<OneTimePreKey>> GetAvailableKeysAsync(Guid preKeyBundleId, int count)
        {
            try
            {
                if (preKeyBundleId == Guid.Empty || count <= 0)
                    return Enumerable.Empty<OneTimePreKey>();

                return await _unitOfWork.OneTimePreKeys.GetAvailableKeysAsync(preKeyBundleId, count);
            }
            catch (Exception ex)
            {
                // Log l'exception ici
                throw new ApplicationException("Error retrieving available keys", ex);
            }
        }

        public async Task<int> GetAvailableKeysCountAsync(Guid preKeyBundleId)
        {
            try
            {
                if (preKeyBundleId == Guid.Empty)
                    return 0;

                return await _unitOfWork.OneTimePreKeys.GetAvailableKeysCountAsync(preKeyBundleId);
            }
            catch (Exception ex)
            {
                // Log l'exception ici
                throw new ApplicationException("Error counting available keys", ex);
            }
        }

        public async Task<bool> MarkKeyAsUsedAsync(Guid keyId)
        {
            try
            {
                if (keyId == Guid.Empty)
                    return false;

                var key = await _unitOfWork.OneTimePreKeys.GetByIdAsync(keyId);
                if (key == null || key.IsUsed)
                    return false;

                await _unitOfWork.OneTimePreKeys.MarkAsUsedAsync(keyId);
                return true;
            }
            catch (Exception ex)
            {
                // Log l'exception ici
                throw new ApplicationException("Error marking key as used", ex);
            }
        }

        public async Task<bool> HasEnoughAvailableKeysAsync(Guid preKeyBundleId, int minimumCount = 10)
        {
            try
            {
                if (preKeyBundleId == Guid.Empty)
                    return false;

                return await _unitOfWork.OneTimePreKeys.HasEnoughAvailableKeysAsync(preKeyBundleId, minimumCount);
            }
            catch (Exception ex)
            {
                // Log l'exception ici
                throw new ApplicationException("Error checking available keys count", ex);
            }
        }

        public async Task<int> CleanupOldUsedKeysAsync(int olderThanDays = 30)
        {
            try
            {
                if (olderThanDays <= 0)
                    return 0;

                return await _unitOfWork.OneTimePreKeys.DeleteOldUsedKeysAsync(olderThanDays);
            }
            catch (Exception ex)
            {
                // Log l'exception ici
                throw new ApplicationException("Error cleaning up old used keys", ex);
            }
        }

        public async Task<(int total, int available, int used)> GetKeyStatsAsync(Guid bundleId)
        {
            try
            {
                if (bundleId == Guid.Empty)
                    return (0, 0, 0);

                return await _unitOfWork.OneTimePreKeys.GetKeyStatsAsync(bundleId);
            }
            catch (Exception ex)
            {
                // Log l'exception ici
                throw new ApplicationException("Error getting key statistics", ex);
            }
        }
    }
}