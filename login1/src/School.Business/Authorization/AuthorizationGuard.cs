using System;
using School.Business.Models;
using School.Shared.Exceptions;

namespace School.Business.Authorization
{
    /// <summary>
    /// حراسة الصلاحيات (RBAC) — كل خدمة تنادي Guard.Require قبل أي عملية.
    /// لا يُعتمد على إخفاء الأزرار في الواجهة كوسيلة أمان (UI ≠ Security).
    /// </summary>
    public static class AuthorizationGuard
    {
        public static void Require(SessionUser user, string permission)
        {
            if (user == null) throw new AuthenticationException();
            if (!user.Has(permission)) throw new ForbiddenException(permission);
        }

        public static bool Allows(SessionUser user, string permission)
        {
            return user != null && user.Has(permission);
        }

        /// <summary>هل يمكن للمستخدم تعديل درجات هذا القسم؟ (أستاذ مادته فقط)</summary>
        public static bool CanEditAssignment(SessionUser user, int teachingAssignmentEmployeeId)
        {
            if (user == null) return false;
            if (user.Has(Permissions.GradesWrite) && (user.Has(Permissions.UsersManage) || user.Has(Permissions.SettingsWrite)))
                return true;   // مدير/مدير نظام
            return false;      // تفصيل ملكية التكليف يُتحقق في GradesService عبر AssignmentOwnership
        }
    }
}
