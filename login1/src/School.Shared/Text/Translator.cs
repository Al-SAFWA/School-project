using System;
using System.Collections.Generic;
using System.Globalization;

namespace School.Shared.Text
{
    /// <summary>
    /// الترجمة العربية/الفرنسية — تنفيذ خفيف بلا مكتبات i18n خارجية.
    /// الاستراتيجية: ملفات Resource (.resx) للترجمة تبقى المصدر الرسمي،
    /// وهذا المترجم يغطي قوالب الرسائل القصيرة والرموز (Error codes) لتوحيدها.
    /// </summary>
    public sealed class Translator
    {
        private static readonly Lazy<Translator> _instance =
            new Lazy<Translator>(() => new Translator());

        public static Translator Current => _instance.Value;

        private readonly Dictionary<string, Dictionary<string, string>> _messages =
            new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase)
            {
                ["ERR_INVALID_CREDENTIALS"] = new Dictionary<string, string>
                {
                    ["ar"] = "اسم المستخدم أو كلمة المرور غير صحيحة.",
                    ["fr"] = "Nom d'utilisateur ou mot de passe incorrect."
                },
                ["ERR_ACCOUNT_LOCKED"] = new Dictionary<string, string>
                {
                    ["ar"] = "الحساب مقفل مؤقتاً بسبب محاولات دخول خاطئة. حاول لاحقاً.",
                    ["fr"] = "Compte temporairement verrouillé. Réessayez plus tard."
                },
                ["ERR_ACCOUNT_DISABLED"] = new Dictionary<string, string>
                {
                    ["ar"] = "الحساب معطّل. راجع مدير النظام.",
                    ["fr"] = "Compte désactivé. Contactez l'administrateur."
                },
                ["ERR_TOKEN_EXPIRED"] = new Dictionary<string, string>
                {
                    ["ar"] = "انتهت صلاحية الجلسة. أعد تسجيل الدخول.",
                    ["fr"] = "Session expirée. Veuillez vous reconnecter."
                },
                ["ERR_FORBIDDEN"] = new Dictionary<string, string>
                {
                    ["ar"] = "ليس لديك صلاحية لتنفيذ هذه العملية.",
                    ["fr"] = "Vous n'avez pas la permission d'effectuer cette action."
                },
                ["ERR_VALIDATION"] = new Dictionary<string, string>
                {
                    ["ar"] = "بيانات غير صحيحة، راجع الحقول المطلوبة.",
                    ["fr"] = "Données invalides, vérifiez les champs requis."
                },
                ["ERR_DUPLICATE"] = new Dictionary<string, string>
                {
                    ["ar"] = "توجد بيانات مكررة (رقم تسجيل أو رقم وطني مستخدم).",
                    ["fr"] = "Données en double (numéro ou identité déjà utilisés)."
                },
                ["ERR_NOT_FOUND"] = new Dictionary<string, string>
                {
                    ["ar"] = "السجل المطلوب غير موجود.",
                    ["fr"] = "Élément introuvable."
                },
                ["MSG_SAVED"] = new Dictionary<string, string>
                {
                    ["ar"] = "تم الحفظ بنجاح.",
                    ["fr"] = "Enregistré avec succès."
                },
                ["MSG_DELETED"] = new Dictionary<string, string>
                {
                    ["ar"] = "تم الحذف بنجاح.",
                    ["fr"] = "Supprimé avec succès."
                }
            };

        private Translator() { }

        /// <summary>ترجمة رمز إلى نص. الرموز غير المعروفة تُرجع كما هي (fail-safe للواجهة).</summary>
        public string T(string code, string lang = "ar")
        {
            if (string.IsNullOrEmpty(code)) return string.Empty;
            lang = NormalizeLanguage(lang);

            // دعم صيغة ERR_FORBIDDEN:Permission
            var root = code;
            var idx = code.IndexOf(':');
            if (idx > 0) root = code.Substring(0, idx);

            Dictionary<string, string> entry;
            if (_messages.TryGetValue(root, out entry))
            {
                string text;
                if (entry.TryGetValue(lang, out text)) return text;
            }
            return code;
        }

        public static string NormalizeLanguage(string lang)
        {
            return string.Equals(lang, "fr", StringComparison.OrdinalIgnoreCase) ? "fr" : "ar";
        }

        /// <summary>اتجاه الواجهة تبعاً للغة.</summary>
        public static bool IsRightToLeft(string lang) => NormalizeLanguage(lang) == "ar";

        /// <summary>أسماء الفصول الدراسية حسب اللغة (تأتي بياناتها من القاعدة بالعربية عموماً).</summary>
        public static string TermName(int sequence, string lang)
        {
            lang = NormalizeLanguage(lang);
            switch (sequence)
            {
                case 1: return lang == "fr" ? "Trimestre 1" : "الفصل الأول";
                case 2: return lang == "fr" ? "Trimestre 2" : "الفصل الثاني";
                case 3: return lang == "fr" ? "Trimestre 3" : "الفصل الثالث";
                default: return lang == "fr" ? "Trimestre " + sequence : "الفصل " + sequence;
            }
        }

        /// <summary>تنسيق الأرقام/المبالغ حسب ثقافة اللغة (fr-MR / ar-MR).</summary>
        public static CultureInfo CultureFor(string lang)
        {
            var name = NormalizeLanguage(lang) == "fr" ? "fr-MR" : "ar-MR";
            try { return CultureInfo.GetCultureInfo(name); }
            catch (CultureNotFoundException) { return CultureInfo.InvariantCulture; }
        }
    }
}
