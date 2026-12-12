using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace School.Presentation.Helpers
{
    /// <summary>
    /// بطاقة مستديرة ملوّنة — بديل محلي عن CyberGroupBox (بلا مكتبة خارجية).
    /// تُستعمل لبطاقتي Administrator و Registrar في شاشة الدخول.
    /// </summary>
    public class RoundedCard : Panel
    {
        private Color _fillColor = Color.White;

        public RoundedCard()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = Color.Transparent;
            Radius = 15;
        }

        /// <summary>لون تعبئة البطاقة (PaleTurquoise / #C0FFC0 كما في التصميم).</summary>
        public Color FillColor
        {
            get { return _fillColor; }
            set { _fillColor = value; Invalidate(); }
        }

        /// <summary>نصف قطر الزوايا.</summary>
        public int Radius { get; set; }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            var rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (var path = UiTheme.RoundedRect(rect, Radius))
            using (var brush = new SolidBrush(_fillColor))
            {
                e.Graphics.FillPath(brush, path);
            }
        }
    }
}
