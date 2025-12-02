using ShadowCat.Core.Entities;
using ShadowCat.Core.Interfaces.Repositories;
using ShadowCat.Core.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ShadowCat.Business.Services
{
    public class PreKeyBundleService : IPreKeyBundleService
    {
        private readonly IUnitOfWork _unitOfWork;

        public PreKeyBundleService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PreKeyBundle?> GetActiveBundleAsync(Guid userId)
        {
            try
            {
                if (userId == Guid.Empty)
                    return null;

                return await _unitOfWork.PreKeyBundles.GetActiveByUserIdAsync(userId);
            }
            catch (Exception ex)
            {
                // Log l'exception ici
                throw new ApplicationException("Error retrieving active bundle", ex);
            }
        }

        public async Task<bool> DeactivateBundleAsync(Guid bundleId)
        {
            try
            {
                if (bundleId == Guid.Empty)
                    return false;

                var bundle = await _unitOfWork.PreKeyBundles.GetByIdAsync(bundleId);
                if (bundle == null)
                    return false;

                bundle.IsActive = false;
                _unitOfWork.PreKeyBundles.Update(bundle);
                await _unitOfWork.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                // Log l'exception ici
                throw new ApplicationException("Error deactivating bundle", ex);
            }
        }

        // Méthodes supplémentaires utiles

        public async Task<PreKeyBundle?> GetBundleWithKeysAsync(Guid bundleId)
        {
            try
            {
                if (bundleId == Guid.Empty)
                    return null;

                return await _unitOfWork.PreKeyBundles.GetWithOneTimeKeysAsync(bundleId);
            }
            catch (Exception ex)
            {
                // Log l'exception ici
                throw new ApplicationException("Error retrieving bundle with keys", ex);
            }
        }

        public async Task<bool> HasActiveBundleAsync(Guid userId)
        {
            try
            {
                if (userId == Guid.Empty)
                    return false;

                return await _unitOfWork.PreKeyBundles.HasActiveBundleAsync(userId);
            }
            catch (Exception ex)
            {
                // Log l'exception ici
                throw new ApplicationException("Error checking active bundle", ex);
            }
        }

        public async Task<IEnumerable<PreKeyBundle>> GetUserBundlesAsync(Guid userId)
        {
            try
            {
                if (userId == Guid.Empty)
                    return Enumerable.Empty<PreKeyBundle>();

                return await _unitOfWork.PreKeyBundles.GetByUserIdAsync(userId);
            }
            catch (Exception ex)
            {
                // Log l'exception ici
                throw new ApplicationException("Error retrieving user bundles", ex);
            }
        }

        public async Task<int> CleanupExpiredBundlesAsync()
        {
            try
            {
                return await _unitOfWork.PreKeyBundles.DeleteExpiredBundlesAsync();
            }
            catch (Exception ex)
            {
                // Log l'exception ici
                throw new ApplicationException("Error cleaning up expired bundles", ex);
            }
        }

        public async Task<IEnumerable<PreKeyBundle>> GetBundlesExpiringSoonAsync(int days = 7)
        {
            try
            {
                if (days <= 0)
                    return Enumerable.Empty<PreKeyBundle>();

                return await _unitOfWork.PreKeyBundles.GetBundlesExpiringInDaysAsync(days);
            }
            catch (Exception ex)
            {
                // Log l'exception ici
                throw new ApplicationException("Error retrieving expiring bundles", ex);
            }
        }
    }
}