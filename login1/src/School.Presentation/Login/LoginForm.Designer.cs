// ============================================================================
//  LoginForm — شاشة تسجيل الدخول
//  الشكل منقول حرفياً من Form1.Designer.cs الأصلي (كل موضع ومقاس ولون):
//    panel2          (0,0) 1860×871   BackColor = SystemColors.ActiveCaption (#99B4D1)
//    pictureBox1     (0,0)  657×871   صورة المبنى
//    "Welcome Back"  (1132,102) 301×46  MSS 20 Bold  → MidnightBlue #191970
//    "Username"      (1177,247) 150×40  MSS 14
//    "Password"      (1177,418) 138×32  MSS 14
//    مربع الاسم      (1121,304) 369×49  أبيض، حد #E0E0E0، زوايا 20
//    مربع الكلمة     (1121,459) 370×48  نفسه
//    زر LOGIN        (1153,554) 291×52  MidnightBlue، زوايا 20، نص #F5F5F5 Arial 11
//    الأيقونات: User(1121,250 44×40) Lock(1121,418 39×35) SignIn(1223,567 38×29)
//
//  ملاحظة تقنية: الأدوات هنا كلها من WinForms + أدوات محلية (Helpers).
//  لا نستخدم ReaLTaiizor في هذا الملف لتفادي التباس الأسماء (Panel/Label/Button).
// ============================================================================
using System.Drawing;
using System.Windows.Forms;
using School.Presentation.Helpers;

namespace School.Presentation.Login
{
    partial class LoginForm
    {
        private Panel pnlPanel;
        private PictureBox pictureBox1;
        private RoundedTextBox txtUsername, txtPassword;
        private RoundedButton btnLogin;
        private Label lblWelcome, lblUsername, lblPassword;
        private Label icUser, icLock, icSignIn;

        /// <summary>ألوان التصميم الأصلي — بالأرقام كما وردت في Form1.Designer.cs.</summary>
        private static readonly Color MidnightBlue = Color.FromArgb(25, 25, 112);      // #191970
        private static readonly Color TextDark     = Color.FromArgb(32, 34, 37);       // #202225
        private static readonly Color TextLight    = Color.FromArgb(245, 245, 245);    // #F5F5F5
        private static readonly Color PenLight     = Color.FromArgb(224, 224, 224);    // #E0E0E0

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // ================= النافذة =================
            this.ClientSize = new Size(1860, 871);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = SystemColors.ActiveCaption;      // نفس panel2
            this.Font = new Font("Microsoft Sans Serif", 9f);
            this.AutoScaleMode = AutoScaleMode.None;

            // ================= panel2 : يغطي النافذة =================
            pnlPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = SystemColors.ActiveCaption,
                Name = "panel2"
            };

            // ================= صورة المبنى =================
            pictureBox1 = new PictureBox
            {
                Location = new Point(0, 0),
                Size = new Size(657, 871),
                SizeMode = PictureBoxSizeMode.StretchImage,
                BackColor = SystemColors.ActiveCaption,
                Image = AppResources.LoginBackground(),
                Name = "pictureBox1"
            };

            // ================= Welcome Back =================
            lblWelcome = new Label
            {
                Text = "Welcome Back",
                Location = new Point(1132, 102),
                Size = new Size(301, 46),
                Font = new Font("Microsoft Sans Serif", 20F, FontStyle.Bold),
                ForeColor = MidnightBlue,
                BackColor = Color.Transparent,
                Name = "linkLabelEdit3"
            };

            // ================= Username =================
            icUser = new Label
            {
                Text = "\uE77B",                                  // أيقونة User (Segoe MDL2 Assets)
                Font = new Font("Segoe MDL2 Assets", 26F),
                ForeColor = MidnightBlue,
                Location = new Point(1121, 250),
                Size = new Size(44, 40),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter,
                Name = "iconPictureBox1"
            };
            lblUsername = new Label
            {
                Text = "Username",
                Location = new Point(1177, 247),
                Size = new Size(150, 40),
                Font = new Font("Microsoft Sans Serif", 14F),
                ForeColor = TextDark,
                BackColor = Color.Transparent,
                Name = "linkLabelEdit1"
            };
            txtUsername = new RoundedTextBox
            {
                Location = new Point(1121, 304),
                Size = new Size(369, 49),
                Font = new Font("Arial", 12F),
                Radius = 20,
                BorderColor = PenLight,
                MaxLength = 50,
                Name = "cyberTextBox1"
            };

            // ================= Password =================
            icLock = new Label
            {
                Text = "\uE72E",                                  // أيقونة Lock
                Font = new Font("Segoe MDL2 Assets", 22F),
                ForeColor = MidnightBlue,
                Location = new Point(1121, 418),
                Size = new Size(39, 35),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter,
                Name = "iconPictureBox2"
            };
            lblPassword = new Label
            {
                Text = "Password",
                Location = new Point(1177, 418),
                Size = new Size(138, 32),
                Font = new Font("Microsoft Sans Serif", 14F),
                ForeColor = TextDark,
                BackColor = Color.Transparent,
                Name = "linkLabelEdit2"
            };
            txtPassword = new RoundedTextBox
            {
                Location = new Point(1121, 459),
                Size = new Size(370, 48),
                Font = new Font("Arial", 12F),
                Radius = 20,
                BorderColor = PenLight,
                MaxLength = 128,
                PasswordChar = '●',
                Name = "cyberTextBox2"
            };

            // ================= زر LOGIN =================
            icSignIn = new Label
            {
                Text = "\uF3B1",                                  // أيقونة SignIn
                Font = new Font("Segoe MDL2 Assets", 16F),
                ForeColor = Color.White,
                Location = new Point(1223, 567),
                Size = new Size(38, 29),
                BackColor = MidnightBlue,
                TextAlign = ContentAlignment.MiddleCenter,
                Name = "iconPictureBox3"
            };
            btnLogin = new RoundedButton
            {
                Text = "LOGIN",
                Location = new Point(1153, 554),
                Size = new Size(291, 52),
                BackColor = MidnightBlue,
                ForeColor = TextLight,
                Font = new Font("Arial", 11F),
                Radius = 20,
                Name = "cyberButton1"
            };


            // ================= التركيب =================
            pnlPanel.Controls.Add(btnLogin);
            pnlPanel.Controls.Add(icSignIn);
            pnlPanel.Controls.Add(txtPassword);
            pnlPanel.Controls.Add(lblPassword);
            pnlPanel.Controls.Add(icLock);
            pnlPanel.Controls.Add(txtUsername);
            pnlPanel.Controls.Add(lblUsername);
            pnlPanel.Controls.Add(icUser);
            pnlPanel.Controls.Add(lblWelcome);
            pnlPanel.Controls.Add(pictureBox1);

            this.Controls.Add(pnlPanel);

            this.ResumeLayout(false);
        }
    }
}
