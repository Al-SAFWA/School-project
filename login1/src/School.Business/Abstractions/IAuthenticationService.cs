using System;
using School.Business.Models;

namespace School.Business.Abstractions
{
    /// <summary>
    /// عقد المصادقة (Authentication).
    /// ملاحظة أمنية: لا تُرجع هذه الواجهة الهاش أبداً، بل نتيجة تحقق + بيانات الجلسة.
    /// </summary>
    public interface IAuthenticationService
    {
        /// <summary>محاولة دخول. ترمي BusinessException برموز خطأ موحّدة.</summary>
        SessionUser Login(string username, string password, string language = "ar");

        /// <summary>تغيير كلمة المرور (يتحقق من السياسة، ويمسح MustChangePassword).</summary>
        void ChangePassword(int userId, string currentPassword, string newPassword, string language = "ar");

        /// <summary>تسجيل خروج (تدقيق فقط — لا جلسات مخزّنة في نسخة سطح المكتب).</summary>
        void Logout(int userId);
    }
}
