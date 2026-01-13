using System.Text.RegularExpressions;
using BCrypt.Net;

namespace ConstructionCRM.Services
{
    public class PasswordService
    {
        private const int BCryptWorkFactor = 12;

        public bool ValidatePassword(string password, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(password))
            {
                errorMessage = "Hasło nie może być puste";
                return false;
            }

            if (password.Length < 8)
            {
                errorMessage = "Hasło musi mieć co najmniej 8 znaków";
                return false;
            }

            if (password.Contains(" "))
            {
                errorMessage = "Hasło nie może zawierać spacji";
                return false;
            }

            if (!Regex.IsMatch(password, @"\d"))
            {
                errorMessage = "Hasło musi zawierać co najmniej jedną cyfrę";
                return false;
            }

            if (!Regex.IsMatch(password, @"[a-zA-Z]"))
            {
                errorMessage = "Hasło musi zawierać co najmniej jedną literę";
                return false;
            }

            return true;
        }

        /// <summary>
        /// Haszuje hasło używając BCrypt (bezpieczne)
        /// </summary>
        public string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password, BCryptWorkFactor);
        }

        /// <summary>
        /// Weryfikuje hasło - obsługuje zarówno BCrypt jak i stare Base64 (backward compatibility)
        /// </summary>
        public bool VerifyPassword(string password, string hashedPassword)
        {
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(hashedPassword))
                return false;

            // Sprawdź czy to BCrypt hash (zaczyna się od $2a$, $2b$ lub $2y$)
            if (hashedPassword.StartsWith("$2"))
            {
                try
                {
                    return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
                }
                catch
                {
                    return false;
                }
            }
            else
            {
                // Stary format Base64 - dla backward compatibility
                // UWAGA: To jest niezabezpieczone! Używane tylko do migracji
                try
                {
                    string oldHash = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(password));
                    return oldHash == hashedPassword;
                }
                catch
                {
                    return false;
                }
            }
        }

        /// <summary>
        /// Sprawdza czy hash jest w starym formacie Base64
        /// </summary>
        public bool IsLegacyHash(string hashedPassword)
        {
            if (string.IsNullOrEmpty(hashedPassword))
                return false;

            // BCrypt hash zaczyna się od $2
            return !hashedPassword.StartsWith("$2");
        }

        /// <summary>
        /// Migruje stare hasło Base64 do BCrypt
        /// Używane automatycznie przy logowaniu
        /// </summary>
        public string MigrateLegacyPassword(string plainPassword)
        {
            return HashPassword(plainPassword);
        }
    }
}
