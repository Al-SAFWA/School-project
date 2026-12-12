using System;
using School.Business.Abstractions;
using School.Business.Authorization;
using School.Business.Models;
using School.Shared.Exceptions;
using School.Shared.Security;

namespace School.Business.Services
{
    /// <summary>
    /// منطق المصادقة: التحقق، القفل بعد محاولات خاطئة، وسياسة كلمة المرور.
    /// كل ما يخص الأمان هنا — ولا شيء منه في الواجهة أو في القاعدة.
    /// </summary>
    public sealed class AuthenticationService : IAuthenticationService
    {
        private const int MaxFailedAttempts = 5;
        private const int LockMinutes = 15;

        private readonly IUserRepository _users;
        private readonly IAuditRepository _audit;

        public AuthenticationService(IUserRepository users, IAuditRepository audit)
        {
            _users = users ?? throw new ArgumentNullException(nameof(users));
            _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        }

        public SessionUser Login(string username, string password, string language = "ar")
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
                throw new BusinessException("ERR_INVALID_CREDENTIALS", language);

            var record = _users.FindByUsername(username.Trim());

            // نفس الرسالة دائماً — لا نكشف إن كان المستخدم موجوداً أم لا
            if (record == null)
                throw new BusinessException("ERR_INVALID_CREDENTIALS", language);

            if (!record.IsActive)
                throw new BusinessException("ERR_ACCOUNT_DISABLED", language);

            if (record.LockedUntilUtc.HasValue && record.LockedUntilUtc.Value > DateTime.UtcNow)
                throw new BusinessException("ERR_ACCOUNT_LOCKED", language);

            // التحقق يحدث داخل طبقة البيانات (الهاش لا يخرج إلى Business)
            if (!_users.VerifyPassword(record.UserId, password))
            {
                short attempts = (short)(record.FailedLoginCount + 1);
                DateTime? lockUntil = attempts >= MaxFailedAttempts
                    ? DateTime.UtcNow.AddMinutes(LockMinutes)
                    : (DateTime?)null;

                _users.RegisterLoginResult(record.UserId, false, lockUntil);
                _audit.Write(record.UserId, "Users", record.UserId.ToString(), "LOGIN", null,
                    "failed_attempt=" + attempts, null);

                throw new BusinessException(lockUntil.HasValue ? "ERR_ACCOUNT_LOCKED" : "ERR_INVALID_CREDENTIALS", language);
            }

            _users.RegisterLoginResult(record.UserId, true, null);
            _audit.Write(record.UserId, "Users", record.UserId.ToString(), "LOGIN", null, "success", null);

            return BuildSession(record);
        }

        public void ChangePassword(int userId, string currentPassword, string newPassword, string language = "ar")
        {
            if (userId <= 0) throw new AuthenticationException();

            if (!_users.VerifyPassword(userId, currentPassword))
                throw new BusinessException("ERR_INVALID_CREDENTIALS", language);

            var errors = PasswordPolicy.Validate(newPassword, language);
            if (errors.Count > 0)
                throw new BusinessException("ERR_VALIDATION:" + string.Join(" ", errors), language);

            if (string.Equals(currentPassword, newPassword, StringComparison.Ordinal))
                throw new BusinessException("ERR_VALIDATION", language);

            _users.UpdatePassword(userId, newPassword);
            _audit.Write(userId, "Users", userId.ToString(), "UPDATE", null, "password_changed", null);
        }

        public void Logout(int userId)
        {
            if (userId > 0)
                _audit.Write(userId, "Users", userId.ToString(), "LOGOUT", null, null, null);
        }

        /* --------------------------- بناء الجلسة --------------------------- */
        private SessionUser BuildSession(UserAuthRecord record)
        {
            return new SessionUser
            {
                UserId = record.UserId,
                Username = record.Username,
                FullName = record.FullName,
                Language = record.Language ?? "ar",
                Roles = _users.GetRoles(record.UserId),
                Permissions = _users.GetPermissions(record.UserId),
                MustChangePassword = record.MustChangePassword
            };
        }

    }
}
