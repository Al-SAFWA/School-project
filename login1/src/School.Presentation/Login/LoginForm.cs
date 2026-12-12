using System;
using System.Windows.Forms;
using School.Presentation.Helpers;

namespace School.Presentation.Login
{
    /// <summary>
    /// تسجيل الدخول — منطق الواجهة فقط (لا SQL ولا قواعد أعمال).
    /// الشكل والتخطيط منقولان حرفياً من التصميم الأصلي: انظر LoginForm.Designer.cs
    /// </summary>
    public partial class LoginForm : Form
    {
        private readonly LoginController _controller;
        private readonly AppSession _app;

        public LoginForm(LoginController controller, AppSession app)
        {
            _controller = controller ?? throw new ArgumentNullException(nameof(controller));
            _app = app ?? throw new ArgumentNullException(nameof(app));

            InitializeComponent();
            WireEvents();
            ApplyBranding();
        }

        private void WireEvents()
        {
            btnLogin.Click += OnLogin;
            AcceptButton = btnLogin;

            // البطاقتان تُظهران اسم المدرسة الحقيقي بدل النص الثابت في التصميم
            boxAdmin.Click += (s, e) => FocusUser();
            boxRegistrar.Click += (s, e) => FocusUser();
        }

        private void FocusUser()
        {
            txtUsername.Focus();
        }

        /// <summary>اسم المدرسة في عنوان النافذة (يأتي من إعدادات المدرسة في القاعدة).</summary>
        private void ApplyBranding()
        {
            Text = _app.SchoolName + " — " + _app.T("APP_NAME");
        }

        private async void OnLogin(object sender, EventArgs e)
        {
            SetBusy(true);
            try
            {
                var result = await _controller.SignInAsync(txtUsername.Value, txtPassword.Value);

                if (!result.Success)
                {
                    SetBusy(false);
                    MessageBox.Show(_app.T(result.Message), _app.T("LOGIN"),
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPassword.Value = string.Empty;
                    txtPassword.Focus();
                    return;
                }

                _app.SetUser(result.User);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                SetBusy(false);
                MessageBox.Show(_app.TranslateException(ex), _app.T("LOGIN"),
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetBusy(bool busy)
        {
            btnLogin.Enabled = !busy;
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
            btnLogin.Text = busy
                ? (_app.Language == "fr" ? "Connexion..." : "جارٍ الدخول…")
                : "LOGIN";
        }
    }
}
