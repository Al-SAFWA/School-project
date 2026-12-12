using System.Drawing;
using System.Windows.Forms;
using School.Presentation.Helpers;

namespace School.Presentation.Shell
{
    partial class MainForm
    {
        private Panel pnlHeader, pnlMenu, pnlContent, pnlBrand;
        private Label lblSchool, lblPhone, lblUserBadge;
        private LinkLabel lnkLanguage;

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.ClientSize = new Size(1180, 720);
            this.MinimumSize = new Size(940, 620);
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = UiTheme.BaseFont;
            this.BackColor = UiTheme.Surface;

            // ================= المحتوى =================
            pnlContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UiTheme.Surface,
                Padding = new Padding(18)
            };

            // ================= القائمة الجانبية (#253444) =================
            pnlMenu = new Panel
            {
                Dock = DockStyle.Right,
                Width = UiTheme.MenuWidth,
                BackColor = UiTheme.Primary
            };

            // شعار/اسم المدرسة أعلى القائمة
            pnlBrand = new Panel
            {
                Dock = DockStyle.Top,
                Height = 96,
                BackColor = UiTheme.PrimaryLight
            };
            var lblBrandName = new Label
            {
                Name = "lblBrandName",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font(UiTheme.FontFamily, 12f, FontStyle.Bold),
                ForeColor = UiTheme.TextOnDark
            };
            var lblBrandSub = new Label
            {
                Name = "lblBrandSub",
                Dock = DockStyle.Bottom,
                Height = 26,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = UiTheme.SmallFont,
                ForeColor = UiTheme.Accent
            };
            pnlBrand.Controls.Add(lblBrandSub);
            pnlBrand.Controls.Add(lblBrandName);

            // ================= الرأس (أبيض) =================
            pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = UiTheme.HeaderHeight,
                BackColor = Color.White,
                Padding = new Padding(18, 0, 18, 0)
            };
            // خط فاصل 3px بلون التمييز
            pnlHeader.Paint += (s, e) =>
            {
                using (var pen = new Pen(UiTheme.Accent, 3f))
                    e.Graphics.DrawLine(pen, 0, pnlHeader.Height - 2, pnlHeader.Width, pnlHeader.Height - 2);
            };

            lblSchool = new Label
            {
                Dock = DockStyle.Right,
                Width = 360,
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font(UiTheme.FontFamily, 13f, FontStyle.Bold),
                ForeColor = UiTheme.Primary
            };

            lblPhone = new Label
            {
                Dock = DockStyle.Right,
                Width = 180,
                TextAlign = ContentAlignment.MiddleRight,
                Font = UiTheme.SmallFont,
                ForeColor = UiTheme.TextSecondary
            };

            lblUserBadge = new Label
            {
                Dock = DockStyle.Left,
                Width = 380,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = UiTheme.TextSecondary,
                Font = UiTheme.SmallFont
            };

            lnkLanguage = new LinkLabel
            {
                Dock = DockStyle.Left,
                Width = 90,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = UiTheme.SmallFont,
                LinkColor = UiTheme.PrimaryLight,
                ActiveLinkColor = UiTheme.Accent,
                VisitedLinkColor = UiTheme.PrimaryLight
            };
            lnkLanguage.Click += lnkLanguage_Click;

            pnlHeader.Controls.Add(lblSchool);
            pnlHeader.Controls.Add(lblPhone);
            pnlHeader.Controls.Add(lblUserBadge);
            pnlHeader.Controls.Add(lnkLanguage);

            // ================= التركيب =================
            this.Controls.Add(pnlContent);
            this.Controls.Add(pnlHeader);
            this.Controls.Add(pnlMenu);
            pnlMenu.Controls.Add(pnlBrand);

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
