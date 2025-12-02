using Microsoft.EntityFrameworkCore;
using ShadowCat.Core.Entities;
using ShadowCat.Core.Interfaces.Repositories;
using ShadowCat.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ShadowCat.Data.Repositories
{
    public class PreKeyBundleRepository : GenericRepository<PreKeyBundle, Guid>, IPreKeyBundleRepository
    {
        public PreKeyBundleRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<PreKeyBundle>> GetByUserIdAsync(Guid userId)
        {
            return await _dbSet
                .Include(b => b.OneTimePreKeys)
                .Include(b => b.User)
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();
        }

        public async Task<PreKeyBundle?> GetActiveByUserIdAsync(Guid userId)
        {
            return await _dbSet
                .Include(b => b.OneTimePreKeys)
                .Include(b => b.User)
                .FirstOrDefaultAsync(b => b.UserId == userId && b.IsActive);
        }

        public async Task<PreKeyBundle?> GetWithOneTimeKeysAsync(Guid bundleId)
        {
            return await _dbSet
                .Include(b => b.OneTimePreKeys)
                .Include(b => b.User)
                .FirstOrDefaultAsync(b => b.Id == bundleId);
        }

        public async Task<IEnumerable<PreKeyBundle>> GetExpiredBundlesAsync()
        {
            return await _dbSet
                .Include(b => b.OneTimePreKeys)
                .Include(b => b.User)
                .Where(b => b.ExpiresAt <= DateTime.UtcNow)
                .OrderBy(b => b.ExpiresAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<PreKeyBundle>> GetBundlesExpiringInDaysAsync(int days)
        {
            var targetDate = DateTime.UtcNow.AddDays(days);
            return await _dbSet
                .Include(b => b.OneTimePreKeys)
                .Include(b => b.User)
                .Where(b => b.ExpiresAt > DateTime.UtcNow && b.ExpiresAt <= targetDate)
                .OrderBy(b => b.ExpiresAt)
                .ToListAsync();
        }

        public async Task<int> GetAvailableOneTimeKeysCountAsync(Guid bundleId)
        {
            return await _context.Set<OneTimePreKey>()
                .CountAsync(k => k.PreKeyBundleId == bundleId && !k.IsUsed);
        }

        public async Task DeactivateOldBundlesAsync(Guid userId)
        {
            var bundles = await _dbSet
                .Where(b => b.UserId == userId && b.IsActive)
                .ToListAsync();

            foreach (var bundle in bundles)
                bundle.IsActive = false;

            await _context.SaveChangesAsync();
        }

        public async Task<int> DeleteExpiredBundlesAsync()
        {
            var expiredBundles = await GetExpiredBundlesAsync();
            _dbSet.RemoveRange(expiredBundles);
            return await _context.SaveChangesAsync();
        }

        public async Task<bool> HasActiveBundleAsync(Guid userId)
        {
            return await _dbSet
                .AnyAsync(b => b.UserId == userId && b.IsActive);
        }
    }
}