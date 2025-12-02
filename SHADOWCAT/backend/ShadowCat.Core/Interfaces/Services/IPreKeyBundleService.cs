using ShadowCat.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShadowCat.Core.Interfaces.Services
{
    /// <summary>
    /// Service responsable de la gestion des bundles de clés pré-signées.
    /// Utilisé lors de l'inscription et lors des rotations de clés.
    /// </summary>
    public interface IPreKeyBundleService
    {
     
        /// <summary>
        /// Récupère le bundle actif d'un utilisateur.
        /// </summary>
        Task<PreKeyBundle?> GetActiveBundleAsync(Guid userId);

        /// <summary>
        /// Désactive un bundle (utilisé si rotation).
        /// </summary>
        Task<bool> DeactivateBundleAsync(Guid bundleId);
    }
}
