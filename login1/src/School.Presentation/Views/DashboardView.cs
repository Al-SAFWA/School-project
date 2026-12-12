using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using School.Presentation.Helpers;

namespace School.Presentation.Views
{
    /// <summary>
    /// لوحة التحكم — أرقام حقيقية من القاعدة، بلا رسوم بيانية ولا تعقيد.
    /// الأرقام تأتي من IDashboardRepository عبر CompositionRoot (لا SQL هنا).
    /// </summary>
    public class DashboardView : UserControl
    {
        private readonly AppSession _app;
        private readonly Composition.CompositionRoot _root;
        private readonly FlowLayoutPanel _cards = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            WrapContents = true,
            AutoScroll = true
        };

        public DashboardView(AppSession app, Composition.CompositionRoot root)
        {
            _app = app ?? throw new ArgumentNullException(nameof(app));
            _root = root ?? throw new ArgumentNullException(nameof(root));
            BackColor = UiTheme.Surface;

            var title = new Label
            {
                Text = _app.Language == "fr" ? "Tableau de bord" : "لوحة التحكم",
                Dock = DockStyle.Top,
                Height = 52,
                Font = new Font(UiTheme.FontFamily, 17f, FontStyle.Bold),
                ForeColor = UiTheme.Primary,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(4, 0, 0, 0)
            };

            Controls.Add(_cards);
            Controls.Add(title);

            LoadCards();
        }

        private void LoadCards()
        {
            try
            {
                var cards = _root.Dashboard.GetCards();
                foreach (var card in cards)
                {
                    var tile = MakeCard(CardTitle(card.Key), card.Value, CardAccent(card.Key));
                    tile.Margin = new Padding(10);
                    _cards.Controls.Add(tile);
                }
            }
            catch (Exception ex)
            {
                var error = new Label
                {
                    Text = _app.TranslateException(ex),
                    ForeColor = UiTheme.Danger,
                    AutoSize = true,
                    Margin = new Padding(10)
                };
                _cards.Controls.Add(error);
            }
        }

        /// <summary>لون مميز لكل بطاقة من نفس عائلة هوية التصميم.</summary>
        private static Color CardAccent(string key)
        {
            switch (key)
            {
                case "Students":     return UiTheme.Accent;
                case "Employees":    return Color.FromArgb(41, 63, 86);
                case "Classes":      return Color.FromArgb(29, 200, 238);
                case "Subjects":     return Color.FromArgb(82, 96, 109);
                case "AbsentToday":  return UiTheme.Danger;
                case "OpenInvoices": return UiTheme.Warning;
                default:             return UiTheme.Primary;
            }
        }

        /// <summary>اسم البطاقة حسب اللغة (بلا نظام ترجمة معقّد).</summary>
        private string CardTitle(string key)
        {
            var isFr = _app.Language == "fr";
            switch (key)
            {
                case "Students":     return isFr ? "Élèves actifs" : "الطلاب النشطون";
                case "Employees":    return isFr ? "Employés" : "الموظفون";
                case "Classes":      return isFr ? "Classes" : "الفصول";
                case "Subjects":     return isFr ? "Matières" : "المواد";
                case "AbsentToday":  return isFr ? "Absents aujourd'hui" : "غياب اليوم";
                case "OpenInvoices": return isFr ? "Factures ouvertes" : "فواتير غير مسددة";
                default:             return key;
            }
        }

        private static CardPanel MakeCard(string title, int value, Color accent)
        {
            var card = new CardPanel
            {
                Size = new Size(UiTheme.CardWidth, UiTheme.CardHeight),
                Padding = new Padding(16, 14, 16, 14)
            };

            // شريط لوني أعلى البطاقة (إحساس نفس عناصر التصميم)
            var stripe = new Panel { Dock = DockStyle.Top, Height = 4, BackColor = accent };
            var number = new Label
            {
                Text = value.ToString(),
                Dock = DockStyle.Fill,
                Font = UiTheme.NumberFont,
                ForeColor = accent,
                TextAlign = ContentAlignment.MiddleCenter
            };
            var caption = new Label
            {
                Text = title,
                Dock = DockStyle.Bottom,
                Height = 30,
                Font = UiTheme.SmallFont,
                ForeColor = Color.FromArgb(82, 96, 109),
                TextAlign = ContentAlignment.MiddleCenter
            };

            card.Controls.Add(number);
            card.Controls.Add(caption);
            card.Controls.Add(stripe);
            return card;
        }
    }
}
