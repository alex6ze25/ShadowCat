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
    /// <summary>
    /// Repository spécifique pour les opérations sur les OneTimePreKeys.
    /// </summary>
    public class OneTimePreKeyRepository : GenericRepository<OneTimePreKey, Guid>, IOneTimePreKeyRepository
    {
        public OneTimePreKeyRepository(ApplicationDbContext context)
            : base(context)
        {
        }

        /// <summary>
        /// Récupère toutes les clés d'un bundle.
        /// </summary>
        public async Task<IEnumerable<OneTimePreKey>> GetByBundleIdAsync(Guid bundleId)
        {
            return await _dbSet
                .Where(k => k.PreKeyBundleId == bundleId)
                .OrderBy(k => k.CreatedAt)
                .ToListAsync();
        }

        /// <summary>
        /// Récupère une clé disponible (non utilisée) d'un bundle.
        /// </summary>
        public async Task<OneTimePreKey?> GetAvailableKeyAsync(Guid bundleId)
        {
            return await _dbSet
                .Where(k => k.PreKeyBundleId == bundleId && !k.IsUsed)
                .OrderBy(k => k.CreatedAt)
                .FirstOrDefaultAsync();
        }

        /// <summary>
        /// Récupère plusieurs clés disponibles.
        /// </summary>
        public async Task<IEnumerable<OneTimePreKey>> GetAvailableKeysAsync(Guid bundleId, int count)
        {
            return await _dbSet
                .Where(k => k.PreKeyBundleId == bundleId && !k.IsUsed)
                .OrderBy(k => k.CreatedAt)
                .Take(count)
                .ToListAsync();
        }

        /// <summary>
        /// Compte le nombre de clés disponibles.
        /// </summary>
        public async Task<int> GetAvailableKeysCountAsync(Guid bundleId)
        {
            return await _dbSet
                .CountAsync(k => k.PreKeyBundleId == bundleId && !k.IsUsed);
        }

        /// <summary>
        /// Compte le nombre de clés utilisées.
        /// </summary>
        public async Task<int> GetUsedKeysCountAsync(Guid bundleId)
        {
            return await _dbSet
                .CountAsync(k => k.PreKeyBundleId == bundleId && k.IsUsed);
        }

        /// <summary>
        /// Marque une clé comme utilisée.
        /// </summary>
        public async Task MarkAsUsedAsync(Guid keyId)
        {
            var key = await _dbSet.FindAsync(keyId);
            if (key != null && !key.IsUsed)
            {
                key.IsUsed = true;
                key.UsedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }

        /// <summary>
        /// Ajoute plusieurs clés en batch (optimisé).
        /// </summary>
        public async Task<int> AddBatchAsync(IEnumerable<OneTimePreKey> keys)
        {
            await _dbSet.AddRangeAsync(keys);
            return await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Supprime les clés utilisées anciennes (nettoyage).
        /// </summary>
        public async Task<int> DeleteOldUsedKeysAsync(int olderThanDays)
        {
            var cutoffDate = DateTime.UtcNow.AddDays(-olderThanDays);
            var oldUsedKeys = await _dbSet
                .Where(k => k.IsUsed && k.UsedAt.HasValue && k.UsedAt.Value <= cutoffDate)
                .ToListAsync();

            _dbSet.RemoveRange(oldUsedKeys);
            return await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Vérifie si un bundle a assez de clés disponibles.
        /// </summary>
        public async Task<bool> HasEnoughAvailableKeysAsync(Guid bundleId, int minimumCount)
        {
            return await _dbSet
                .CountAsync(k => k.PreKeyBundleId == bundleId && !k.IsUsed) >= minimumCount;
        }

        // Méthodes supplémentaires utiles

        /// <summary>
        /// Marque plusieurs clés comme utilisées en une seule opération.
        /// </summary>
        public async Task<int> MarkMultipleAsUsedAsync(IEnumerable<Guid> keyIds)
        {
            var keys = await _dbSet
                .Where(k => keyIds.Contains(k.Id) && !k.IsUsed)
                .ToListAsync();

            foreach (var key in keys)
            {
                key.IsUsed = true;
                key.UsedAt = DateTime.UtcNow;
            }

            return await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Récupère les statistiques d'utilisation des clés pour un bundle.
        /// </summary>
        public async Task<(int total, int available, int used)> GetKeyStatsAsync(Guid bundleId)
        {
            var total = await _dbSet.CountAsync(k => k.PreKeyBundleId == bundleId);
            var available = await _dbSet.CountAsync(k => k.PreKeyBundleId == bundleId && !k.IsUsed);
            var used = await _dbSet.CountAsync(k => k.PreKeyBundleId == bundleId && k.IsUsed);

            return (total, available, used);
        }

        /// <summary>
        /// Supprime toutes les clés d'un bundle.
        /// </summary>
        public async Task<int> DeleteAllByBundleAsync(Guid bundleId)
        {
            var keys = await _dbSet
                .Where(k => k.PreKeyBundleId == bundleId)
                .ToListAsync();

            _dbSet.RemoveRange(keys);
            return await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Récupère les clés utilisées récemment.
        /// </summary>
        public async Task<IEnumerable<OneTimePreKey>> GetRecentlyUsedKeysAsync(int hours)
        {
            var cutoffDate = DateTime.UtcNow.AddHours(-hours);
            return await _dbSet
                .Include(k => k.PreKeyBundle)
                .Where(k => k.IsUsed && k.UsedAt.HasValue && k.UsedAt.Value >= cutoffDate)
                .OrderByDescending(k => k.UsedAt)
                .ToListAsync();
        }

        /// <summary>
        /// Vérifie si une clé existe et est disponible.
        /// </summary>
        public async Task<bool> IsKeyAvailableAsync(Guid keyId)
        {
            return await _dbSet
                .AnyAsync(k => k.Id == keyId && !k.IsUsed);
        }

        /// <summary>
        /// Récupère la plus ancienne clé disponible d'un bundle.
        /// </summary>
        public async Task<OneTimePreKey?> GetOldestAvailableKeyAsync(Guid bundleId)
        {
            return await _dbSet
                .Where(k => k.PreKeyBundleId == bundleId && !k.IsUsed)
                .OrderBy(k => k.CreatedAt)
                .FirstOrDefaultAsync();
        }

        /// <summary>
        /// Récupère les clés créées après une certaine date.
        /// </summary>
        public async Task<IEnumerable<OneTimePreKey>> GetKeysCreatedAfterAsync(DateTime date)
        {
            return await _dbSet
                .Where(k => k.CreatedAt >= date)
                .OrderBy(k => k.CreatedAt)
                .ToListAsync();
        }
    }
}