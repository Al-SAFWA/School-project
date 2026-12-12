using System;
using School.Business.Abstractions;
using School.Business.Authorization;
using School.Business.Models;
using School.Shared.Exceptions;

namespace School.Business.Services
{
    /// <summary>
    /// إعدادات المدرسة. تُقرأ لكل مستخدم (الاسم/الشعار)، وتُعدَّل بصلاحية Settings.Write فقط.
    /// لا تحتوي أي شيء خاص بقاعدة بيانات معيّنة — نفس الكود يعمل لأي مدرسة.
    /// </summary>
    public sealed class SettingsService
    {
        private readonly ISettingsRepository _settings;
        private readonly IAuditRepository _audit;

        public SettingsService(ISettingsRepository settings, IAuditRepository audit)
        {
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
            _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        }

        /// <summary>تُستدعى عند بدء التطبيق وقبل تسجيل الدخول (لتسمية النافذة والشعار).</summary>
        public SchoolProfile GetProfile()
        {
            return _settings.GetSchoolProfile();
        }

        public void SaveProfile(SessionUser user, SchoolProfile profile)
        {
            AuthorizationGuard.Require(user, Permissions.SettingsWrite);

            if (profile == null) throw new BusinessException("ERR_VALIDATION", user.Language);
            if (string.IsNullOrWhiteSpace(profile.NameAr) && string.IsNullOrWhiteSpace(profile.NameFr))
                throw new BusinessException("ERR_VALIDATION", user.Language);
            if (profile.DefaultLanguage != "ar" && profile.DefaultLanguage != "fr")
                throw new BusinessException("ERR_VALIDATION", user.Language);

            profile.NameAr = profile.NameAr?.Trim();
            profile.NameFr = profile.NameFr?.Trim();
            _settings.SaveSchoolProfile(profile);

            _audit.Write(user.UserId, "SchoolSettings", "0", "UPDATE", null,
                "name=" + (profile.NameAr ?? profile.NameFr), null);
        }

        /// <summary>معلومات الترخيص/النسخة — لشاشة «حول» والدعم.</summary>
        public DeploymentInfo GetDeployment(SessionUser user, string appVersion)
        {
            if (user == null) throw new AuthenticationException();
            return _settings.GetDeploymentInfo(appVersion);
        }
    }
}
