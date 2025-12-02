using System;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ShadowCat.Business.Helpers
{
   
        public static class PasswordHelper
        {
            /// <summary>
            /// Hashe un mot de passe en clair
            /// </summary>
            public static string HashPassword(string password)
            {
                // BCrypt ajoute automatiquement un salt unique
                return BCrypt.Net.BCrypt.HashPassword(password);
            }

            /// <summary>
            /// Vérifie si un mot de passe correspond à son hash
            /// </summary>
            public static bool VerifyPassword(string password, string hash)
            {
                try
                {
                    return BCrypt.Net.BCrypt.Verify(password, hash);
                }
                catch
                {
                    // En cas d'erreur (hash invalide), retourner false
                    return false;
                }
            }

            /// <summary>
            /// Génère un mot de passe aléatoire
            /// </summary>
            public static string GenerateRandomPassword(int length = 12)
            {
                const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%^&*";
                var random = new Random();
                return new string(Enumerable.Repeat(chars, length)
                    .Select(s => s[random.Next(s.Length)]).ToArray());
            }

            /// <summary>
            /// Vérifie la force d'un mot de passe
            /// </summary>
            public static bool IsPasswordStrong(string password)
            {
                if (string.IsNullOrEmpty(password) || password.Length < 8)
                    return false;

                bool hasUpper = password.Any(char.IsUpper);
                bool hasLower = password.Any(char.IsLower);
                bool hasDigit = password.Any(char.IsDigit);
                bool hasSpecial = password.Any(ch => !char.IsLetterOrDigit(ch));

                return hasUpper && hasLower && hasDigit && hasSpecial;
            }

            /// <summary>
            /// Obtient le niveau de force du mot de passe
            /// </summary>
            public static PasswordStrength GetPasswordStrength(string password)
            {
                if (string.IsNullOrEmpty(password))
                    return PasswordStrength.VeryWeak;

                int score = 0;

                // Longueur
                if (password.Length >= 8) score++;
                if (password.Length >= 12) score++;
                if (password.Length >= 16) score++;

                // Complexité
                if (password.Any(char.IsUpper)) score++;
                if (password.Any(char.IsLower)) score++;
                if (password.Any(char.IsDigit)) score++;
                if (password.Any(ch => !char.IsLetterOrDigit(ch))) score++;

                return score switch
                {
                    >= 7 => PasswordStrength.VeryStrong,
                    >= 5 => PasswordStrength.Strong,
                    >= 3 => PasswordStrength.Medium,
                    >= 2 => PasswordStrength.Weak,
                    _ => PasswordStrength.VeryWeak
                };
            }
        }

        public enum PasswordStrength
        {
            VeryWeak,
            Weak,
            Medium,
            Strong,
            VeryStrong
        }
    }


