using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShadowCat.Core.DTOs.Requests
{
    public class ChangePasswordDto
    {
        /// <summary> 
        /// Mot de passe actuel pour vérification 
        /// </summary> 
        [Required(ErrorMessage = "Current password is required")]
        [DataType(DataType.Password)]
        public string CurrentPassword { get; set; } = string.Empty;

        /// <summary> 
        /// Nouveau mot de passe 
        /// Mêmes règles de complexité que l'inscription 
        /// </summary> 
        [Required(ErrorMessage = "New password is required")]
        [StringLength(100, MinimumLength = 6,
            ErrorMessage = "Password must be between 6 and 100 characters")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{6,}$",
            ErrorMessage = "Password must meet complexity requirements")]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; } = string.Empty;

        /// <summary> 
        /// Confirmation du nouveau mot de passe 
        /// </summary> 
        [Required(ErrorMessage = "Password confirmation is required")]
        [Compare("NewPassword", ErrorMessage = "Passwords do not match")]
        [DataType(DataType.Password)]
        public string ConfirmNewPassword { get; set; } = string.Empty;

        /// <summary> 
        /// Déconnexion de tous les appareils après changement 
        /// </summary> 
        public bool LogoutAllDevices { get; set; } = true;
    }
}
