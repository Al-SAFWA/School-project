// ============================================================================
//  طبقة التحكم — LoginController
//  مسؤوليتها: تنسيق بين الواجهة وخدمة المصادقة فقط (بلا SQL وبلا قواعد أعمال).
// ============================================================================
using System;
using System.Threading.Tasks;
using School.Business.Abstractions;
using School.Business.Models;
using School.Shared.Exceptions;

namespace School.Presentation.Login
{
    public sealed class LoginResult
    {
        public bool Success { get; set; }
        public SessionUser User { get; set; }
        public string Message { get; set; }
    }

    public sealed class LoginController
    {
        private readonly IAuthenticationService _auth;

        public LoginController(IAuthenticationService auth)
        {
            _auth = auth ?? throw new ArgumentNullException(nameof(auth));
        }

        /// <summary>
        /// تنفيذ تسجيل الدخول على خيط خلفي حتى لا تتجمد الواجهة أثناء PBKDF2 (≈200ms).
        /// </summary>
        public Task<LoginResult> SignInAsync(string username, string password)
        {
            return Task.Run(() =>
            {
                try
                {
                    var user = _auth.Login(username, password, "ar");
                    return new LoginResult { Success = true, User = user };
                }
                catch (BusinessException ex)
                {
                    return new LoginResult { Success = false, Message = ex.Code };
                }
            });
        }

        public async Task ChangePasswordAsync(int userId, string current, string next)
            => await Task.Run(() => _auth.ChangePassword(userId, current, next));
    }
}
