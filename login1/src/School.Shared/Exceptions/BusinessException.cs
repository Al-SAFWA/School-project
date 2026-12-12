using System;

namespace School.Shared.Exceptions
{
    /// <summary>خطأ متوقع من منطق العمل — يحمل رمزاً يُترجَم في الواجهة (لا نص تقني).</summary>
    public class BusinessException : Exception
    {
        public string Code { get; }
        public string Lang { get; }

        public BusinessException(string code, string lang = "ar", Exception inner = null)
            : base(code, inner)
        {
            Code = code;
            Lang = lang;
        }
    }

    /// <summary>رفض بسبب نقص صلاحية (OWASP A01 – Broken Access Control).</summary>
    public class ForbiddenException : BusinessException
    {
        public ForbiddenException(string permission)
            : base("ERR_FORBIDDEN:" + permission) { }
    }

    /// <summary>خطأ مصادقة موحّد — لا نكشف الفرق بين «مستخدم غير موجود» و«كلمة مرور خاطئة».</summary>
    public class AuthenticationException : BusinessException
    {
        public AuthenticationException() : base("ERR_INVALID_CREDENTIALS") { }
    }
}
