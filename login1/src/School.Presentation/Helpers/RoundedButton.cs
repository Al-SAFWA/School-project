using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace School.Presentation.Helpers
{
    /// <summary>
    /// زر بزوايا مستديرة — بديل محلي عن CyberButton (بلا مكتبة خارجية).
    /// نسخة طبق الأصل من زر LOGIN في التصميم الأصلي:
    ///   خلفية MidnightBlue #191970، نص #F5F5F5، Arial 11، زوايا 20.
    /// </summary>
    public class RoundedButton : Button
    {
        private bool _hover;

        public RoundedButton()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);

            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            BackColor = Color.FromArgb(25, 25, 112);   // MidnightBlue
            ForeColor = Color.FromArgb(245, 245, 245);
            Font = new Font("Arial", 11F);
            Cursor = Cursors.Hand;
            Radius = 20;
        }

        /// <summary>نصف قطر الزوايا (20 كما في التصميم).</summary>
        public int Radius { get; set; }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            var back = Enabled
                ? (_hover ? ControlPaint.Light(BackColor, 0.18f) : BackColor)
                : ControlPaint.Light(BackColor, 0.35f);

            var rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (var path = UiTheme.RoundedRect(rect, Radius))
            using (var brush = new SolidBrush(back))
            {
                e.Graphics.FillPath(brush, path);
            }

            TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }
}
