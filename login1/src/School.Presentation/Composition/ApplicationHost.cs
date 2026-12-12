using System;
using System.Windows.Forms;
using School.Presentation.Login;

namespace School.Presentation.Composition
{
    /// <summary>

    /// </summary>
    public static class ApplicationHost
    {
        /// <summary>يُرجع true إذا نُفّذت الدورة بالكامل (دخول + الشاشة الرئيسية).</summary>
        public static bool Start()
        {
            var composition = CompositionRoot.Create();
            var app = new AppSession();

            // هوية المدرسة تُقرأ قبل الدخول حتى يظهر اسمها/شعارها في الشاشة
            try { app.SetSchool(composition.SettingsService.GetProfile()); }
            catch { /* القاعدة غير مهيأة بعد: نكمل بالاسم الافتراضي */ }

            using (var login = new LoginForm(new LoginController(composition.AuthService), app))
            {
                if (login.ShowDialog() != DialogResult.OK) return false;
            }

            app.Root = composition;

            // بعد نجاح الدخول: افتح الشاشة الرئيسية
            Application.Run(new Shell.MainForm(app, composition));
            return true;
        }
    }
}
