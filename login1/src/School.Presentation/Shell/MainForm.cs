using System;
using System.Collections.Generic;
using System.Windows.Forms;
using School.Presentation.Helpers;

namespace School.Presentation.Shell
{
    /// <summary>
    /// الشاشة الرئيسية — قائمة جانبية داكنة (#253444) + رأس أبيض + منطقة محتوى.
    /// بسيطة، وبنفس هوية التصميم الأصلي.
    /// </summary>
    public partial class MainForm : Form
    {
        private readonly AppSession _app;
        private readonly Composition.CompositionRoot _root;
        private readonly List<MenuButton> _buttons = new List<MenuButton>();

        public MainForm(AppSession app, Composition.CompositionRoot root)
        {
            _app = app ?? throw new ArgumentNullException(nameof(app));
            _root = root ?? throw new ArgumentNullException(nameof(root));

            InitializeComponent();
            ApplyLanguage();
            BuildMenu();
            Select(0);
        }

        /* ==================== القائمة ==================== */

        private void BuildMenu()
        {
            foreach (var button in _buttons) { pnlMenu.Controls.Remove(button); button.Dispose(); }
            _buttons.Clear();

            AddMenu("DASHBOARD", "لوحة التحكم", "Tableau de bord",
                () => new Views.DashboardView(_app, _root));

            // الإخفاء حسب الصلاحية — التحقق الحقيقي داخل Business
            if (_app.Can("Students.Read"))
                AddMenu("STUDENTS", "الطلاب", "Élèves",
                    () => new Views.PlaceholderView(_app, "STUDENTS"));

            if (_app.Can("Grades.Read"))
                AddMenu("GRADES", "الدرجات", "Notes",
                    () => new Views.PlaceholderView(_app, "GRADES"));

            if (_app.Can("Attendance.Read"))
                AddMenu("ATTENDANCE", "الحضور والغياب", "Présence",
                    () => new Views.PlaceholderView(_app, "ATTENDANCE"));

            if (_app.Can("Fees.Read"))
                AddMenu("FINANCE", "الرسوم والمدفوعات", "Frais et paiements",
                    () => new Views.PlaceholderView(_app, "FINANCE"));

            if (_app.Can("Settings.Write"))
                AddMenu("SETTINGS", "الإعدادات", "Paramètres",
                    () => new Views.PlaceholderView(_app, "SETTINGS"));

            // زر الخروج أسفل القائمة
            var logout = new MenuButton(_app.Language == "fr" ? "Déconnexion" : "خروج");
            logout.Click += (s, e) => Close();
            pnlMenu.Controls.Add(logout);
            logout.BringToFront();
        }

        private void AddMenu(string key, string ar, string fr, Func<System.Windows.Forms.UserControl> factory)
        {
            var button = new MenuButton(_app.Language == "fr" ? fr : ar) { Tag = key };
            int index = _buttons.Count;
            button.Click += (s, e) => Select(index);
            button.Tag = new Tuple<string, Func<System.Windows.Forms.UserControl>>(key, factory);

            pnlMenu.Controls.Add(button);
            button.BringToFront();
            _buttons.Add(button);
        }

        /// <summary>تحديد عنصر: نُبرزه ونعرض صفحته (تُنشأ عند الطلب فقط).</summary>
        private void Select(int index)
        {
            if (index < 0 || index >= _buttons.Count) return;

            for (int i = 0; i < _buttons.Count; i++) _buttons[i].Selected = (i == index);

            var tuple = (Tuple<string, Func<System.Windows.Forms.UserControl>>)_buttons[index].Tag;
            ShowPage(tuple.Item2());
        }

        private void ShowPage(UserControl page)
        {
            var old = new Control[pnlContent.Controls.Count];
            pnlContent.Controls.CopyTo(old, 0);
            pnlContent.Controls.Clear();
            foreach (var c in old) c.Dispose();

            page.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(page);
        }

        /* ==================== اللغة والاتجاه ==================== */

        private void ApplyLanguage()
        {
            UiTheme.ApplyDirection(this, _app.IsRtl);

            Text = _app.SchoolName + " — " + _app.T("APP_NAME");
            lblSchool.Text = _app.SchoolName;
            lblPhone.Text = string.IsNullOrWhiteSpace(_app.School.Phone) ? string.Empty : "☎ " + _app.School.Phone;
            lblUserBadge.Text = _app.CurrentUser != null
                ? _app.CurrentUser.FullName + "  •  " + string.Join(" / ", _app.CurrentUser.Roles)
                : string.Empty;

            lnkLanguage.Text = _app.Language == "ar" ? "Français" : "العربية";

            // القائمة تنتقل لليسار في الفرنسية
            pnlMenu.Dock = _app.IsRtl ? DockStyle.Right : DockStyle.Left;

            var brandName = pnlBrand.Controls["lblBrandName"] as Label;
            var brandSub = pnlBrand.Controls["lblBrandSub"] as Label;
            if (brandName != null) brandName.Text = _app.SchoolName;
            if (brandSub != null) brandSub.Text = _app.T("APP_SUBTITLE");
        }

        private void lnkLanguage_Click(object sender, EventArgs e)
        {
            _app.SetLanguage(_app.Language == "ar" ? "fr" : "ar");
            ApplyLanguage();
            BuildMenu();
            Select(0);
        }
    }
}
