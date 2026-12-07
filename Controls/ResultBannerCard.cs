using System.Drawing;
using System.Windows.Forms;
using EidVerify.WinForms.Theme;

namespace EidVerify.WinForms.Controls
{
    /// <summary>
    /// Banner hiển thị trạng thái kết quả gọi API (Loading / Success / Warning / Error) kèm badge HTTP & độ trễ.
    /// </summary>
    public sealed class ResultBannerCard : RoundedPanel
    {
        private readonly Label _lblTitle;
        private readonly Label _lblSubtitle;
        private readonly StatusBadge _badge;

        public ResultBannerCard(string initialTitle, string initialSubtitle)
        {
            Dock = DockStyle.Fill;
            CornerRadius = 12;
            FillColor = UiPalette.CardBg;
            BorderColor = UiPalette.BorderSubtle;
            LeftAccentColor = UiPalette.BorderInput;
            Padding = new Padding(18, 12, 16, 12);

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2,
                BackColor = Color.Transparent
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            _lblTitle = new Label
            {
                Text = initialTitle,
                Dock = DockStyle.Fill,
                UseMnemonic = false,
                ForeColor = UiPalette.TextPrimary,
                Font = UiFonts.BannerTitle,
                TextAlign = ContentAlignment.MiddleLeft
            };

            _lblSubtitle = new Label
            {
                Text = initialSubtitle,
                Dock = DockStyle.Fill,
                UseMnemonic = false,
                ForeColor = UiPalette.TextSecondary,
                Font = UiFonts.BodyMedium,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };

            _badge = new StatusBadge("CHƯA GỌI", UiPalette.SubtleSurface, UiPalette.TextMuted)
            {
                Height = 28,
                Anchor = AnchorStyles.Right | AnchorStyles.Top,
                Margin = new Padding(8, 2, 0, 0)
            };

            layout.Controls.Add(_lblTitle, 0, 0);
            layout.Controls.Add(_badge, 1, 0);
            layout.Controls.Add(_lblSubtitle, 0, 1);
            layout.SetColumnSpan(_lblSubtitle, 2);

            Controls.Add(layout);
        }

        public void SetLoading(string title, string subtitle) =>
            ApplyState(UiPalette.BlueSoft, UiPalette.Blue, UiPalette.BlueText, title, subtitle, "ĐANG GỬI", UiPalette.CardBg, UiPalette.BlueText);

        public void SetSuccess(string title, string subtitle, string badgeText) =>
            ApplyState(UiPalette.EmeraldSoft, UiPalette.Emerald, UiPalette.EmeraldText, title, subtitle, badgeText, UiPalette.CardBg, UiPalette.EmeraldText);

        public void SetWarning(string title, string subtitle, string badgeText) =>
            ApplyState(UiPalette.AmberSoft, UiPalette.Amber, UiPalette.AmberText, title, subtitle, badgeText, UiPalette.CardBg, UiPalette.AmberText);

        public void SetError(string title, string subtitle, string badgeText) =>
            ApplyState(UiPalette.RedSoft, UiPalette.Red, UiPalette.RedText, title, subtitle, badgeText, UiPalette.CardBg, UiPalette.RedText);

        private void ApplyState(
            Color fillColor,
            Color accentColor,
            Color titleColor,
            string title,
            string subtitle,
            string badgeText,
            Color badgeBg,
            Color badgeFg)
        {
            FillColor = fillColor;
            LeftAccentColor = accentColor;
            BorderColor = ControlPaint.Light(accentColor, 0.45f);
            Invalidate();

            _lblTitle.ForeColor = titleColor;
            _lblTitle.Text = title;
            _lblSubtitle.ForeColor = UiPalette.TextPrimary;
            _lblSubtitle.Text = subtitle;
            _badge.SetState(badgeText, badgeBg, badgeFg);
        }
    }
}
