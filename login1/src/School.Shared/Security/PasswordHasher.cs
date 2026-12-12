using System;
using System.Security.Cryptography;
using System.Text;

namespace School.Shared.Security
{
    /// <summary>
    /// تشفير كلمات المرور: PBKDF2-HMAC-SHA256 مع Salt عشوائي لكل مستخدم.
    /// الصيغة المخزنة: PBKDF2$iterations$saltBase64$hashBase64
    /// (يُكتب يدوياً بلا مكتبات خارجية — لا اعتماد على حزم طرف ثالث)
    /// </summary>
    public static class PasswordHasher
    {
        private const string Prefix = "PBKDF2";
        private const int DefaultIterations = 210000;   // متوافق مع OWASP 2023+
        private const int SaltSize = 16;
        private const int KeySize = 32;

        public static string Hash(string password, int iterations = DefaultIterations)
        {
            if (password == null) throw new ArgumentNullException(nameof(password));

            var salt = new byte[SaltSize];
            using (var rng = RandomNumberGenerator.Create())
                rng.GetBytes(salt);

            var key = DeriveKey(password, salt, iterations);
            return string.Join("$", Prefix,
                iterations.ToString(),
                Convert.ToBase64String(salt),
                Convert.ToBase64String(key));
        }

        /// <summary>
        /// تحقّق ثابت الزمن (Constant-Time) لتفادي هجمات التوقيت.
        /// </summary>
        public static bool Verify(string password, string stored)
        {
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(stored))
                return false;

            var parts = stored.Split('$');
            if (parts.Length != 4 || parts[0] != Prefix)
                return false;

            int iterations;
            if (!int.TryParse(parts[1], out iterations) || iterations < 10000)
                return false;

            byte[] salt, expected;
            try
            {
                salt = Convert.FromBase64String(parts[2]);
                expected = Convert.FromBase64String(parts[3]);
            }
            catch (FormatException)
            {
                return false;
            }

            var actual = DeriveKey(password, salt, iterations);
            return FixedTimeEquals(actual, expected);
        }

        /// <summary>هل يحتاج الهاش ترقية (عدد دورات أقل من الحالي)؟</summary>
        public static bool NeedsUpgrade(string stored)
        {
            var parts = stored?.Split('$');
            int it;
            return parts == null || parts.Length != 4
                   || !int.TryParse(parts[1], out it)
                   || it < DefaultIterations;
        }

        private static byte[] DeriveKey(string password, byte[] salt, int iterations)
        {
            using (var pbkdf2 = new Rfc2898DeriveBytes(
                       Encoding.UTF8.GetBytes(password), salt, iterations, HashAlgorithmName.SHA256))
            {
                return pbkdf2.GetBytes(KeySize);
            }
        }

        /// <summary>مقارنة بايتات بزمن ثابت (XOR تراكمي) — لا يخرج من الحلقة مبكراً.</summary>
        public static bool FixedTimeEquals(byte[] a, byte[] b)
        {
            if (a == null || b == null) return false;
            if (a.Length != b.Length) return false;

            int diff = 0;
            for (int i = 0; i < a.Length; i++) diff |= a[i] ^ b[i];
            return diff == 0;
        }
    }
}
