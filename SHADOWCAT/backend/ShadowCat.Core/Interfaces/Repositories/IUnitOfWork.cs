using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShadowCat.Core.Interfaces.Repositories
{
    /// <summary>
    /// Interface UnitOfWork pour orchestrer les repositories et gérer les transactions
    /// </summary>
    public interface IUnitOfWork : IDisposable
    {
        IUserRepository Users { get; }
        IPreKeyBundleRepository PreKeyBundles { get; }
        IOneTimePreKeyRepository OneTimePreKeys { get; }

        /// <summary>
        /// Sauvegarde toutes les modifications dans la base de données
        /// </summary>
        /// <returns>Le nombre d'entités affectées</returns>
        Task<int> SaveChangesAsync();

        /// <summary>
        /// Débute une transaction
        /// </summary>
        Task BeginTransactionAsync();

        /// <summary>
        /// Valide la transaction en cours
        /// </summary>
        Task CommitTransactionAsync();

        /// <summary>
        /// Annule la transaction en cours
        /// </summary>
        Task RollbackTransactionAsync();
    }
}