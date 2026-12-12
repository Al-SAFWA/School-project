using System;
using System.Drawing;
using System.Windows.Forms;
using School.Presentation.Helpers;

namespace School.Presentation.Views
{
    /// <summary>
    /// صفحة مؤقتة للشاشات التي لم تُبنَ بعد (طلاب، درجات…).
    /// تُستبدل واحدة واحدة في المراحل القادمة — بلا نافذة منبثقة ولا تكرار.
    /// </summary>
    public class PlaceholderView : UserControl
    {
        public PlaceholderView(AppSession app, string titleKey)
        {
            BackColor = UiTheme.Surface;
            Padding = new Padding(0);

            var title = new Label
            {
                Text = app.T(titleKey),
                Dock = DockStyle.Top,
                Height = 52,
                Font = new Font(UiTheme.FontFamily, 17f, FontStyle.Bold),
                ForeColor = UiTheme.Primary,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(4, 0, 0, 0)
            };

            var card = new Helpers.CardPanel { Dock = DockStyle.Fill, Padding = new Padding(24) };
            card.Controls.Add(new Label
            {
                Text = app.Language == "fr"
                    ? "Cet écran sera construit à l'étape suivante."
                    : "هذه الشاشة ستُبنى في المرحلة القادمة.",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = UiTheme.TextSecondary,
                Font = new Font(UiTheme.FontFamily, 11f)
            });

            Controls.Add(card);
            Controls.Add(title);
        }
    }
}
