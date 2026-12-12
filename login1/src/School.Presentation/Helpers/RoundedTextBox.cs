using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace School.Presentation.Helpers
{
    /// <summary>
    /// مربع نص بزوايا مستديرة — بديل محلي عن CyberTextBox (بلا مكتبة خارجية).
    /// شكل النسخ — نسخة طبق الأصل من التصميم الأصلي:
    ///   خلفية بيضاء، حد رمادي #E0E0E0، نصف قطر الزوايا 20.
    /// </summary>
    public class RoundedTextBox : UserControl
    {
        private readonly TextBox _inner;
        private int _radius;

        public RoundedTextBox()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);

            BackColor = Color.White;

            _inner = new TextBox
            {
                BorderStyle = BorderStyle.None,
                Font = new Font("Arial", 12F),
                BackColor = Color.White,
                ForeColor = Color.Black
            };
            // إعادة توجيه أحداث مربع النص الداخلي إلى هذا العنصر
            _inner.TextChanged += (s, e) => OnTextChanged(EventArgs.Empty);
            _inner.KeyDown     += (s, e) => OnKeyDown(e);
            _inner.Enter       += (s, e) => OnEnter(e);
            Controls.Add(_inner);
        }

        /// <summary>نص الحقل.</summary>
        public string Value
        {
            get { return _inner.Text; }
            set { _inner.Text = value ?? string.Empty; }
        }

        /// <summary>حرف الإخفاء (لكلمة المرور).</summary>
        public char PasswordChar
        {
            get { return _inner.PasswordChar; }
            set { _inner.PasswordChar = value; }
        }

        public int MaxLength
        {
            get { return _inner.MaxLength; }
            set { _inner.MaxLength = value; }
        }

        /// <summary>نصف قطر الزوايا (20 كما في التصميم الأصلي).</summary>
        public int Radius
        {
            get { return _radius; }
            set { _radius = value; LayoutInner(); Invalidate(); }
        }

        /// <summary>لون الحد (يُقرأ من التصميم: #E0E0E0).</summary>
        public Color BorderColor { get; set; } = Color.FromArgb(224, 224, 224);

        public override Font Font
        {
            get { return base.Font; }
            set
            {
                base.Font = value;
                if (_inner != null) { _inner.Font = value; LayoutInner(); }
            }
        }

        public new void Focus() { _inner.Focus(); }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            LayoutInner();
        }

        private void LayoutInner()
        {
            if (_inner == null) return;
            int padX = 16;
            int h = _inner.PreferredHeight;
            _inner.SetBounds(padX, (Height - h) / 2, Math.Max(10, Width - padX * 2), h);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.Clear(BackColor);

            var rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (var path = UiTheme.RoundedRect(rect, _radius))
            using (var fill = new SolidBrush(Color.White))
            using (var pen = new Pen(BorderColor))
            {
                e.Graphics.FillPath(fill, path);
                e.Graphics.DrawPath(pen, path);
            }
        }
    }
}
