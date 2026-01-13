using System;
using System.Text.RegularExpressions;

namespace ConstructionCRM.Services
{
    /// <summary>
    /// Centralny helper do walidacji danych wejściowych
    /// </summary>
    public static class ValidationHelper
    {
        /// <summary>
        /// Waliduje adres email
        /// </summary>
        public static bool IsValidEmail(string email, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(email))
            {
                errorMessage = "Email nie może być pusty";
                return false;
            }

            var emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            if (!Regex.IsMatch(email, emailPattern))
            {
                errorMessage = "Nieprawidłowy format email";
                return false;
            }

            return true;
        }

        /// <summary>
        /// Waliduje numer telefonu (polski format)
        /// </summary>
        public static bool IsValidPhone(string phone, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(phone))
            {
                errorMessage = "Numer telefonu nie może być pusty";
                return false;
            }

            // Usuń spacje, myślniki i nawiasy
            var cleanPhone = Regex.Replace(phone, @"[\s\-\(\)]", "");

            // Sprawdź czy zawiera tylko cyfry i opcjonalnie + na początku
            if (!Regex.IsMatch(cleanPhone, @"^\+?\d{9,15}$"))
            {
                errorMessage = "Nieprawidłowy format numeru telefonu (wymagane 9-15 cyfr)";
                return false;
            }

            return true;
        }

        /// <summary>
        /// Waliduje kwotę pieniężną
        /// </summary>
        public static bool IsValidAmount(decimal amount, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (amount < 0)
            {
                errorMessage = "Kwota nie może być ujemna";
                return false;
            }

            if (amount > 1000000)
            {
                errorMessage = "Kwota przekracza maksymalną wartość (1,000,000)";
                return false;
            }

            return true;
        }

        /// <summary>
        /// Waliduje wymiary okna
        /// </summary>
        public static bool IsValidDimension(int dimension, string dimensionName, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (dimension <= 0)
            {
                errorMessage = $"{dimensionName} musi być większy od 0";
                return false;
            }

            if (dimension > 500)
            {
                errorMessage = $"{dimensionName} przekracza maksymalną wartość (500 cm)";
                return false;
            }

            return true;
        }

        /// <summary>
        /// Waliduje kod pocztowy (polski format)
        /// </summary>
        public static bool IsValidPostalCode(string postalCode, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(postalCode))
            {
                errorMessage = "Kod pocztowy nie może być pusty";
                return false;
            }

            if (!Regex.IsMatch(postalCode, @"^\d{2}-\d{3}$"))
            {
                errorMessage = "Nieprawidłowy format kodu pocztowego (wymagany format: XX-XXX)";
                return false;
            }

            return true;
        }

        /// <summary>
        /// Waliduje czy tekst nie jest pusty
        /// </summary>
        public static bool IsNotEmpty(string text, string fieldName, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(text))
            {
                errorMessage = $"{fieldName} nie może być pusty";
                return false;
            }

            return true;
        }

        /// <summary>
        /// Waliduje długość tekstu
        /// </summary>
        public static bool IsValidLength(string text, string fieldName, int minLength, int maxLength, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrEmpty(text))
            {
                errorMessage = $"{fieldName} nie może być pusty";
                return false;
            }

            if (text.Length < minLength)
            {
                errorMessage = $"{fieldName} musi mieć co najmniej {minLength} znaków";
                return false;
            }

            if (text.Length > maxLength)
            {
                errorMessage = $"{fieldName} może mieć maksymalnie {maxLength} znaków";
                return false;
            }

            return true;
        }

        /// <summary>
        /// Waliduje datę (nie może być w przeszłości)
        /// </summary>
        public static bool IsValidFutureDate(DateTime date, string fieldName, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (date < DateTime.Now.Date)
            {
                errorMessage = $"{fieldName} nie może być datą z przeszłości";
                return false;
            }

            return true;
        }

        /// <summary>
        /// Waliduje stan magazynowy
        /// </summary>
        public static bool IsValidStock(decimal quantity, decimal minStock, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (quantity < 0)
            {
                errorMessage = "Stan magazynowy nie może być ujemny";
                return false;
            }

            if (minStock < 0)
            {
                errorMessage = "Minimalny stan nie może być ujemny";
                return false;
            }

            if (minStock > quantity)
            {
                errorMessage = "Minimalny stan nie może być większy niż aktualny stan";
                return false;
            }

            return true;
        }
    }
}
