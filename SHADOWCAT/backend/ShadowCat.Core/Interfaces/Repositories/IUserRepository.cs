using ShadowCat.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShadowCat.Core.Interfaces.Repositories
{
    public interface IUserRepository : IGenericRepository<User, Guid>
    {
        // Méthodes de recherche spécifiques
        Task<User?> GetByUsernameAsync(string username);
        Task<User?> GetByPhoneNumberAsync(string phoneNumber);
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetByUsernameOrEmailAsync(string usernameOrEmail);
        Task<bool> UsernameExistsAsync(string username);
        Task<bool> PhoneNumberExistsAsync(string phoneNumber);
        Task<bool> EmailExistsAsync(string email);
        Task<bool> IsEmailUniqueAsync(string email, Guid? excludeUserId = null);

        // Méthodes métier spécifiques
        Task<IEnumerable<User>> GetOnlineUsersAsync();
        Task<IEnumerable<User>> GetVerifiedActiveUsersAsync();
        Task UpdateLastSeenAsync(Guid userId);
        Task SetOnlineStatusAsync(Guid userId, bool isOnline);
        Task MarkPhoneAsVerifiedAsync(Guid userId);
        Task MarkEmailAsVerifiedAsync(Guid userId);
        Task<User?> GetWithPreKeyBundlesAsync(Guid userId);
        Task<User?> GetByRefreshTokenAsync(string refreshToken);
        Task UpdateRefreshTokenAsync(Guid userId, string? refreshToken, DateTime? expiryTime);
    }
}