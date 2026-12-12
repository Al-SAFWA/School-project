using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace School.Presentation.Helpers
{
    /// <summary>
    /// زر مستدير بلون الهوية (#1DC8EE) — نفس إحساس أزرار التصميم الأصلي.
    /// لون النص داكن لأن التباين على اللون الفاتح يحتاج ذلك (WCAG AA).
    /// </summary>
    public class AccentButton : Button
    {
        private bool _hover;

        public AccentButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            BackColor = UiTheme.Accent;
            ForeColor = UiTheme.Primary;      // #253444 على #1DC8EE = تباين جيد
            Font = UiTheme.HeaderFont;
            Cursor = Cursors.Hand;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
        }

        protected override void OnMouseEnter(System.EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(System.EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            var back = _hover ? ControlPaint.Light(UiTheme.Accent, 0.2f) : UiTheme.Accent;
            using (var path = UiTheme.RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), 6))
            using (var brush = new SolidBrush(back))
            {
                e.Graphics.FillPath(brush, path);
            }

            TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }
}
