using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace School.Presentation.Helpers
{
    /// <summary>
    /// هوية الواجهة — مستخرجة من تصميمكم الأصلي (بلا تخمين):
    ///   #253444 و #294056  → القائمة الجانبية/اللوحات الداكنة (الأكثر استخداماً: 1882 مرة)
    ///   #1DC8EE            → اللون المميّز (أزرار/أيقونات)
    ///   #F5F5F5 و #E0E0E0  → الخلفية والحدود
    ///   Arial / Segoe UI   → الخطوط الأصلية
    /// كل الألوان تُستخدم عبر أسماء دلالية (Primary/Danger) بدل تكرار الأرقام في 20 ملفاً.
    /// </summary>
    public static class UiTheme
    {
        /* ---------- الهوية الأصلية ---------- */
        public static readonly Color Primary      = Color.FromArgb(37, 52, 68);     // #253444
        public static readonly Color PrimaryLight = Color.FromArgb(41, 63, 86);     // #294056 (تدرّج)
        public static readonly Color Accent       = Color.FromArgb(29, 200, 238);   // #1DC8EE
        public static readonly Color Surface      = Color.FromArgb(245, 245, 245);  // #F5F5F5
        public static readonly Color Border       = Color.FromArgb(224, 224, 224);  // #E0E0E0

        /* ---------- دلالية (حالة) ---------- */
        public static readonly Color Danger    = Color.FromArgb(192, 57, 43);
        public static readonly Color Success   = Color.FromArgb(30, 132, 73);
        public static readonly Color Warning   = Color.FromArgb(211, 131, 17);
        public static readonly Color TextOnDark = Color.FromArgb(245, 245, 245);    // #F5F5F5 كما في تصميمكم
        public static readonly Color TextPrimary   = Color.FromArgb(31, 41, 51);
        public static readonly Color TextSecondary = Color.FromArgb(82, 96, 109);

        /* ---------- الخطوط (من التصميم: Segoe UI 9 و Arial 11) ---------- */
        public const string FontFamily = "Segoe UI";
        public static readonly Font BaseFont   = new Font(FontFamily, 10f);
        public static readonly Font SmallFont  = new Font(FontFamily, 8.5f);
        public static readonly Font TitleFont  = new Font(FontFamily, 17f, FontStyle.Bold);
        public static readonly Font HeaderFont = new Font(FontFamily, 10f, FontStyle.Bold);
        public static readonly Font NumberFont = new Font(FontFamily, 26f, FontStyle.Bold);

        /* ---------- مقاسات وحركة ---------- */
        public const int MenuWidth = 230;
        public const int HeaderHeight = 60;
        public const int CardWidth = 210;
        public const int CardHeight = 120;
        public const int Radius = 8;

        /* ---------- أدوات ---------- */

        /// <summary>اتجاه الواجهة حسب اللغة (عربي = يمين لليسار).</summary>
        public static void ApplyDirection(Form form, bool rtl)
        {
            form.RightToLeft = rtl ? RightToLeft.Yes : RightToLeft.No;
            form.RightToLeftLayout = rtl;
        }

        /// <summary>بنية زوايا مستديرة (نفس إحساس عناصر ReaLTaiizor بلا مكتبة).</summary>
        public static GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            var path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        /// <summary>زر مسطّح بزوايا مستديرة — يُستخدم في كل الشاشات.</summary>
        public static Button FlatButton(string text, Color backColor, Color foreColor, int width, int height)
        {
            var button = new Button
            {
                Text = text,
                Width = width,
                Height = height,
                FlatStyle = FlatStyle.Flat,
                BackColor = backColor,
                ForeColor = foreColor,
                Font = HeaderFont,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = ControlPaint.Light(backColor, 0.15f);
            return button;
        }
    }
}
