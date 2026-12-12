using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using School.Presentation.Helpers;

namespace School.Presentation.Shell
{
    /// <summary>
    /// زر القائمة الجانبية: خلفية داكنة #253444، وعند التحديد شريط أيسر بلون #1DC8EE.
    /// عنصر واحد يُعاد استخدامه لكل عناصر القائمة (لا تكرار في الـ Designer).
    /// </summary>
    public class MenuButton : Button
    {
        private bool _hover;
        private bool _selected;

        public MenuButton(string text)
        {
            Text = text;
            Dock = DockStyle.Top;
            Height = 46;
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            BackColor = UiTheme.Primary;
            ForeColor = UiTheme.TextOnDark;
            Font = UiTheme.BaseFont;
            TextAlign = ContentAlignment.MiddleLeft;
            Padding = new Padding(18, 0, 0, 0);
            Cursor = Cursors.Hand;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
        }

        public bool Selected
        {
            get { return _selected; }
            set { _selected = value; Invalidate(); }
        }

        protected override void OnMouseEnter(System.EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(System.EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            var back = _selected ? UiTheme.PrimaryLight
                     : _hover    ? Color.FromArgb(48, 68, 90)
                                 : UiTheme.Primary;

            using (var brush = new SolidBrush(back))
                e.Graphics.FillRectangle(brush, ClientRectangle);

            if (_selected)
            {
                using (var accent = new SolidBrush(UiTheme.Accent))
                    e.Graphics.FillRectangle(accent, 0, 0, 4, Height);
            }

            var fore = _selected ? UiTheme.Accent : UiTheme.TextOnDark;
            var flags = TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis;
            TextRenderer.DrawText(e.Graphics, Text, Font,
                new Rectangle(Padding.Left, 0, Width - Padding.Left - 8, Height), fore, flags);
        }
    }
}
