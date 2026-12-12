using System;
using System.Collections.Generic;

namespace School.Shared.Security
{
    /// <summary>
    /// قواعد التحقق من كلمة المرور — لا نستخدم مكتبة تحقق خارجية.
    /// </summary>
    public static class PasswordPolicy
    {
        public const int MinLength = 10;
        public const int MaxLength = 128;   // حد أقصى يمنع DoS على PBKDF2

        /// <summary>كلمات مرور شائعة/ضعيفة نرفضها صراحةً.</summary>
        private static readonly HashSet<string> Common = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "password", "password1", "123456789", "12345678", "qwerty123",
            "admin123", "admin1234", "school123", "azerty123", "motdepasse",
            "changezmoi", "changeme", "administrator", "welcome123"
        };

        /// <summary>يُرجع رسائل الخطأ بلغة الواجهة (ar/fr).</summary>
        public static IReadOnlyList<string> Validate(string password, string lang = "ar")
        {
            var errors = new List<string>();
            if (password == null) password = string.Empty;

            if (password.Length < MinLength)
                errors.Add(lang == "fr"
                    ? $"Le mot de passe doit contenir au moins {MinLength} caractères."
                    : $"كلمة المرور يجب أن تكون {MinLength} أحرف على الأقل.");

            if (password.Length > MaxLength)
                errors.Add(lang == "fr"
                    ? $"Le mot de passe ne doit pas dépasser {MaxLength} caractères."
                    : $"كلمة المرور يجب أن لا تتجاوز {MaxLength} حرفاً.");

            if (!HasUpper(password)) errors.Add(lang == "fr" ? "Ajoutez une majuscule." : "أضف حرفاً كبيراً (A-Z).");
            if (!HasLower(password)) errors.Add(lang == "fr" ? "Ajoutez une minuscule." : "أضف حرفاً صغيراً (a-z).");
            if (!HasDigit(password)) errors.Add(lang == "fr" ? "Ajoutez un chiffre." : "أضف رقماً (0-9).");
            if (!HasSymbol(password)) errors.Add(lang == "fr" ? "Ajoutez un symbole." : "أضف رمزاً (!@#$…).");

            if (Common.Contains(password))
                errors.Add(lang == "fr" ? "Mot de passe trop courant." : "كلمة المرور شائعة جداً.");

            return errors;
        }

        public static bool IsValid(string password, string lang = "ar") => Validate(password, lang).Count == 0;

        private static bool HasUpper(string s) { foreach (var c in s) if (char.IsUpper(c)) return true; return false; }
        private static bool HasLower(string s) { foreach (var c in s) if (char.IsLower(c)) return true; return false; }
        private static bool HasDigit(string s) { foreach (var c in s) if (char.IsDigit(c)) return true; return false; }
        private static bool HasSymbol(string s)
        {
            foreach (var c in s)
                if (!char.IsLetterOrDigit(c) && !char.IsWhiteSpace(c)) return true;
            return false;
        }
    }
}
