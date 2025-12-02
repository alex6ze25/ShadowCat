using Microsoft.EntityFrameworkCore.Storage;
using ShadowCat.Core.Interfaces.Repositories;
using ShadowCat.Data.Context;
using ShadowCat.Data.Repositories;
using System;
using System.Threading.Tasks;

namespace ShadowCat.Data.UnitOfWork
{
    /// <summary>
    /// Implémentation du pattern Unit of Work
    /// Gère les transactions et coordonne les repositories
    /// </summary>
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private IDbContextTransaction? _transaction;

        // Repositories lazy loading
        private IUserRepository? _userRepository;
        private IPreKeyBundleRepository? _preKeyBundleRepository;
        private IOneTimePreKeyRepository? _oneTimePreKeyRepository;

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Repository pour la gestion des utilisateurs
        /// </summary>
        public IUserRepository Users
        {
            get
            {
                _userRepository ??= new UserRepository(_context);
                return _userRepository;
            }
        }

        /// <summary>
        /// Repository pour la gestion des PreKeyBundles
        /// </summary>
        public IPreKeyBundleRepository PreKeyBundles
        {
            get
            {
                _preKeyBundleRepository ??= new PreKeyBundleRepository(_context);
                return _preKeyBundleRepository;
            }
        }

        /// <summary>
        /// Repository pour la gestion des OneTimePreKeys
        /// </summary>
        public IOneTimePreKeyRepository OneTimePreKeys
        {
            get
            {
                _oneTimePreKeyRepository ??= new OneTimePreKeyRepository(_context);
                return _oneTimePreKeyRepository;
            }
        }

        /// <summary>
        /// Sauvegarde toutes les modifications dans la base de données
        /// </summary>
        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Débute une transaction
        /// </summary>
        public async Task BeginTransactionAsync()
        {
            _transaction = await _context.Database.BeginTransactionAsync();
        }

        /// <summary>
        /// Valide la transaction en cours
        /// </summary>
        public async Task CommitTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.CommitAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        /// <summary>
        /// Annule la transaction en cours
        /// </summary>
        public async Task RollbackTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        /// <summary>
        /// Libère les ressources
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Libération conditionnelle des ressources
        /// </summary>
        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                _transaction?.Dispose();
                _context.Dispose();
            }
        }
    }
}