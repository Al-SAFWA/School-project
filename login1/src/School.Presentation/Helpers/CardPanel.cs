using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace School.Presentation.Helpers
{
    /// <summary>
    /// بطاقة بزوايا مستديرة وظل خفيف — بديل بسيط لعناصر ReaLTaiizor الثقيلة.
    /// كل شيء داخلها يُوضع بـ Dock (لا إحداثيات يدوية).
    /// </summary>
    public class CardPanel : Panel
    {
        private int _radius = UiTheme.Radius;

        public CardPanel()
        {
            BackColor = Color.White;
            DoubleBuffered = true;
            Padding = new Padding(16);
            Margin = new Padding(8);
        }

        public int Radius
        {
            get { return _radius; }
            set { _radius = value; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (var path = UiTheme.RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), _radius))
            using (var brush = new SolidBrush(BackColor))
            using (var pen = new Pen(UiTheme.Border))
            {
                // ظل خفيف
                using (var shadow = new SolidBrush(Color.FromArgb(14, 0, 0, 0)))
                {
                    var shadowRect = new Rectangle(2, 3, Width - 3, Height - 3);
                    using (var shadowPath = UiTheme.RoundedRect(shadowRect, _radius))
                        e.Graphics.FillPath(shadow, shadowPath);
                }

                e.Graphics.FillPath(brush, path);
                e.Graphics.DrawPath(pen, path);
            }
        }
    }
}
