using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ShadowCat.Core.Interfaces.Repositories
{
    /// <summary>
    /// Interface générique pour les opérations CRUD de base
    /// Implémente le pattern Repository avec type d'ID générique
    /// </summary>
    /// <typeparam name="T">Type de l'entité</typeparam>
    /// <typeparam name="TId">Type de l'ID (Guid, int, etc.)</typeparam>
    public interface IGenericRepository<T, TId> where T : class
    {
        // ========== CREATE Operations ==========
        Task<T> AddAsync(T entity);
        Task AddRangeAsync(IEnumerable<T> entities);

        // ========== READ Operations ==========
        Task<T?> GetByIdAsync(TId id);
        Task<IEnumerable<T>> GetAllAsync();
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
        Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate);
        Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate);
        Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null);

        // ========== READ with Pagination ==========
        Task<IEnumerable<T>> GetPagedAsync(int pageNumber, int pageSize);
        Task<(IEnumerable<T> items, int totalCount)> GetPagedAsync(
            int pageNumber,
            int pageSize,
            Expression<Func<T, bool>>? filter = null,
            Expression<Func<T, object>>? orderBy = null,
            bool ascending = true);

        // ========== UPDATE Operations ==========
        void Update(T entity);
        void UpdateRange(IEnumerable<T> entities);

        // ========== DELETE Operations ==========
        void Remove(T entity);
        void RemoveRange(IEnumerable<T> entities);

        // ========== SAVE Operations ==========
        Task<int> SaveChangesAsync();

        // ========== Advanced Operations ==========
        Task<T?> GetWithIncludesAsync(
            Expression<Func<T, bool>> predicate,
            params string[] includeProperties);

        Task<IEnumerable<T>> FromSqlRawAsync(string sql, params object[] parameters);
    }
}