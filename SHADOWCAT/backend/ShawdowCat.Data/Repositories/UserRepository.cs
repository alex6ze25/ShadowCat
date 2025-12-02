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
    public class UserRepository : GenericRepository<User, Guid>, IUserRepository
    {
        public UserRepository(ApplicationDbContext context) : base(context)
        {
        }

        public override async Task<User?> GetByIdAsync(Guid id)
        {
            return await _dbSet
                .Include(u => u.PreKeyBundles)
                    .ThenInclude(b => b.OneTimePreKeys)
                .FirstOrDefaultAsync(u => u.Id == id);
        }
        public async Task<bool> IsEmailUniqueAsync(string email, Guid? excludeUserId = null)
        {
            var query = _dbSet.Where(u => u.Email.ToLower() == email.ToLower());

            if (excludeUserId.HasValue)
            {
                query = query.Where(u => u.Id != excludeUserId.Value);
            }

            return !await query.AnyAsync();
        }

        public async Task<User?> GetByUsernameOrEmailAsync(string usernameOrEmail)
        {
            return await _dbSet
                .Include(u => u.PreKeyBundles)
                    .ThenInclude(b => b.OneTimePreKeys)
                .FirstOrDefaultAsync(u =>
                    u.Username.ToLower() == usernameOrEmail.ToLower() ||
                    u.Email.ToLower() == usernameOrEmail.ToLower());
        }

        public override async Task<IEnumerable<User>> GetAllAsync()
        {
            return await _dbSet
                .Include(u => u.PreKeyBundles)
                    .ThenInclude(b => b.OneTimePreKeys)
                .ToListAsync();
        }

        public async Task<User?> GetByUsernameAsync(string username)
        {
            return await _dbSet
                .Include(u => u.PreKeyBundles)
                    .ThenInclude(b => b.OneTimePreKeys)
                .FirstOrDefaultAsync(u => u.Username.ToLower() == username.ToLower());
        }

        public async Task<User?> GetByPhoneNumberAsync(string phoneNumber)
        {
            return await _dbSet
                .Include(u => u.PreKeyBundles)
                    .ThenInclude(b => b.OneTimePreKeys)
                .FirstOrDefaultAsync(u => u.PhoneNumber == phoneNumber);
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _dbSet
                .Include(u => u.PreKeyBundles)
                    .ThenInclude(b => b.OneTimePreKeys)
                .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());
        }
        

        /// <summary>
        /// Récupère un utilisateur par username ou email (utile pour la connexion).
        /// </summary>
       
        public async Task<bool> UsernameExistsAsync(string username)
        {
            return await _dbSet
                .AnyAsync(u => u.Username.ToLower() == username.ToLower());
        }

        public async Task<bool> PhoneNumberExistsAsync(string phoneNumber)
        {
            return await _dbSet
                .AnyAsync(u => u.PhoneNumber == phoneNumber);
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _dbSet
                .AnyAsync(u => u.Email.ToLower() == email.ToLower());
        }

        public async Task<IEnumerable<User>> GetOnlineUsersAsync()
        {
            return await _dbSet
                .Include(u => u.PreKeyBundles)
                    .ThenInclude(b => b.OneTimePreKeys)
                .Where(u => u.IsOnline)
                .OrderBy(u => u.Username)
                .ToListAsync();
        }

        public async Task<IEnumerable<User>> GetVerifiedActiveUsersAsync()
        {
            return await _dbSet
                .Include(u => u.PreKeyBundles)
                    .ThenInclude(b => b.OneTimePreKeys)
                .Where(u => u.IsActive && u.IsPhoneVerified && u.IsEmailVerified)
                .OrderBy(u => u.Username)
                .ToListAsync();
        }

        public async Task UpdateLastSeenAsync(Guid userId)
        {
            var user = await _dbSet.FindAsync(userId);
            if (user != null)
            {
                user.LastSeen = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }

        public async Task SetOnlineStatusAsync(Guid userId, bool isOnline)
        {
            var user = await _dbSet.FindAsync(userId);
            if (user != null)
            {
                user.IsOnline = isOnline;
                if (isOnline)
                    user.LastSeen = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }

        public async Task MarkPhoneAsVerifiedAsync(Guid userId)
        {
            var user = await _dbSet.FindAsync(userId);
            if (user != null)
            {
                user.IsPhoneVerified = true;
                await _context.SaveChangesAsync();
            }
        }
        
        public async Task MarkEmailAsVerifiedAsync(Guid userId)
        {
            var user = await _dbSet.FindAsync(userId);
            if (user != null)
            {
                user.IsEmailVerified = true;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<User?> GetWithPreKeyBundlesAsync(Guid userId)
        {
            return await _dbSet
                .Include(u => u.PreKeyBundles)
                    .ThenInclude(b => b.OneTimePreKeys)
                .FirstOrDefaultAsync(u => u.Id == userId);
        }

        public async Task<User?> GetByRefreshTokenAsync(string refreshToken)
        {
            return await _dbSet
                .Include(u => u.PreKeyBundles)
                    .ThenInclude(b => b.OneTimePreKeys)
                .FirstOrDefaultAsync(u => u.RefreshToken == refreshToken);
        }

        public async Task UpdateRefreshTokenAsync(Guid userId, string? refreshToken, DateTime? expiryTime)
        {
            var user = await _dbSet.FindAsync(userId);
            if (user != null)
            {
                user.RefreshToken = refreshToken;
                user.RefreshTokenExpiryTime = expiryTime;
                await _context.SaveChangesAsync();
            }
        }

        // Méthodes utilitaires supplémentaires
        public async Task<IEnumerable<User>> SearchUsersAsync(string searchTerm)
        {
            var loweredSearch = searchTerm.ToLower();
            return await _dbSet
                .Include(u => u.PreKeyBundles)
                .Where(u => u.Username.ToLower().Contains(loweredSearch) ||
                           u.Email.ToLower().Contains(loweredSearch) ||
                           (u.FirstName != null && u.FirstName.ToLower().Contains(loweredSearch)) ||
                           (u.LastName != null && u.LastName.ToLower().Contains(loweredSearch)))
                .OrderBy(u => u.Username)
                .ToListAsync();
        }
    }
}