using System.Drawing;
using System.IO;
using System.Reflection;

namespace School.Presentation.Helpers
{
    /// <summary>
    /// موارد التطبيق (الصور) مضمّنة داخل الملف التنفيذي — لا ملفات خارجية تُفقد.
    /// </summary>
    public static class AppResources
    {
        /// <summary>صورة شاشة الدخول (pictureBox1) — من موارد التصميم الأصلي.</summary>
        public static Image LoginBackground()
        {
            var asm = Assembly.GetExecutingAssembly();
            using (var stream = asm.GetManifestResourceStream("School.Presentation.Resources.login-background.jpeg"))
            {
                if (stream == null) return null;
                return Image.FromStream(stream);
            }
        }
    }
}
