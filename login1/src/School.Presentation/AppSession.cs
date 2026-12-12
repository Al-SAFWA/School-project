using System;
using System.Collections.Generic;
using System.Globalization;
using School.Business.Models;
using School.Shared.Exceptions;
using School.Shared.Text;

namespace School.Presentation
{
    /// <summary>
    /// Context التطبيق: اللغة الحالية + المستخدم الحالي + الترجمة + تنسيق الأرقام.
    /// كائن واحد مشترك (Composition Root يمرّره)، بلا حالة ثابتة (static) قابلة للتسريب.
    /// </summary>
    public sealed class AppSession
    {
        private readonly Translator _translator = Translator.Current;

        public SessionUser CurrentUser { get; private set; }

        /// <summary>مركّب الطبقات — يُمرَّر مرة واحدة عند بدء التطبيق.</summary>
        public Composition.CompositionRoot Root { get; set; }

        /// <summary>هوية المدرسة (الاسم/الشعار/العملة) — تُحمّل قبل الدخول.</summary>
        public SchoolProfile School { get; private set; } = new SchoolProfile();

        public void SetSchool(SchoolProfile profile)
        {
            if (profile == null) return;
            School = profile;
            if (CurrentUser == null) Language = Translator.NormalizeLanguage(profile.DefaultLanguage);
        }

        /// <summary>عنوان النافذة/الشريط: اسم المدرسة بلغة الواجهة.</summary>
        public string SchoolName => School.NameFor(Language);
        public string Language { get; private set; } = "ar";
        public bool IsRtl => Translator.IsRightToLeft(Language);
        public CultureInfo Culture => Translator.CultureFor(Language);

        public void SetLanguage(string lang)
        {
            Language = Translator.NormalizeLanguage(lang);
        }

        public void SetUser(SessionUser user)
        {
            CurrentUser = user ?? throw new ArgumentNullException(nameof(user));
            if (!string.IsNullOrEmpty(user.Language)) Language = Translator.NormalizeLanguage(user.Language);
        }

        public string T(string code)
        {
            var message = _translator.T(code, Language);
            return message == code ? UiText.Get(code, Language) : message;
        }

        /// <summary>ترجمة أي استثناء إلى رسالة عربية/فرنسية آمنة للعرض (لا نصوص تقنية).</summary>
        public string TranslateException(Exception ex)
        {
            if (ex is BusinessException bex) return _translator.T(bex.Code, Language);
            return _translator.T("ERR_UNEXPECTED", Language);
        }

        /// <summary>الصلاحيات تُستخدم لإخفاء عناصر الواجهة فقط (الأمان الحقيقي في Business).</summary>
        public bool Can(string permission) => CurrentUser != null && CurrentUser.Has(permission);
    }

    /// <summary>موارد نصية للواجهة (ar/fr). تُستبدل لاحقاً بملفات .resx إن رغبت.</summary>
    public static class UiText
    {
        private static readonly Dictionary<string, Dictionary<string, string>> Map =
            new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase)
            {
                ["APP_NAME"]        = new() { ["ar"] = "نظام إدارة المدرسة", ["fr"] = "Gestion Scolaire" },
                ["APP_SUBTITLE"]    = new() { ["ar"] = "النسخة المهنية", ["fr"] = "Édition professionnelle" },
                ["USERNAME"]        = new() { ["ar"] = "اسم المستخدم", ["fr"] = "Nom d'utilisateur" },
                ["PASSWORD"]        = new() { ["ar"] = "كلمة المرور", ["fr"] = "Mot de passe" },
                ["REMEMBER_ME"]     = new() { ["ar"] = "تذكّرني", ["fr"] = "Se souvenir de moi" },
                ["LOGIN"]           = new() { ["ar"] = "دخول", ["fr"] = "Se connecter" },
                ["LOGOUT"]          = new() { ["ar"] = "خروج", ["fr"] = "Déconnexion" },
                ["DASHBOARD"]       = new() { ["ar"] = "لوحة التحكم", ["fr"] = "Tableau de bord" },
                ["STUDENTS"]        = new() { ["ar"] = "الطلاب", ["fr"] = "Élèves" },
                ["GRADES"]          = new() { ["ar"] = "الدرجات", ["fr"] = "Notes" },
                ["ATTENDANCE"]      = new() { ["ar"] = "الحضور", ["fr"] = "Présence" },
                ["FINANCE"]         = new() { ["ar"] = "الرسوم والمدفوعات", ["fr"] = "Frais et paiements" },
                ["REPORTS"]         = new() { ["ar"] = "التقارير", ["fr"] = "Rapports" },
                ["AUDIT"]           = new() { ["ar"] = "سجل التدقيق", ["fr"] = "Journal d'audit" },
                ["SETTINGS"]        = new() { ["ar"] = "الإعدادات", ["fr"] = "Paramètres" },
                ["ERR_UNEXPECTED"]  = new() { ["ar"] = "حدث خطأ غير متوقع. راجع سجل النظام.", ["fr"] = "Erreur inattendue. Consultez le journal." },
                ["CHANGE_PASSWORD"] = new() { ["ar"] = "تغيير كلمة المرور", ["fr"] = "Changer le mot de passe" },
                ["CURRENT_PASSWORD"] = new() { ["ar"] = "كلمة المرور الحالية", ["fr"] = "Mot de passe actuel" },
                ["NEW_PASSWORD"]    = new() { ["ar"] = "كلمة المرور الجديدة", ["fr"] = "Nouveau mot de passe" },
                ["SAVE"]            = new() { ["ar"] = "حفظ", ["fr"] = "Enregistrer" },
                ["CANCEL"]          = new() { ["ar"] = "إلغاء", ["fr"] = "Annuler" }
            };

        public static string Get(string key, string lang)
        {
            lang = Translator.NormalizeLanguage(lang);
            Dictionary<string, string> entry;
            if (Map.TryGetValue(key, out entry) && entry.TryGetValue(lang, out var text)) return text;
            return key;
        }
    }
}
