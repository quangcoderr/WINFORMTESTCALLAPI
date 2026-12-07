using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using EidVerify.WinForms.Controls;

namespace EidVerify.WinForms.Theme
{
    public static class UiPalette
    {
        public static readonly Color HeaderDark = Color.FromArgb(15, 23, 42);
        public static readonly Color HeaderDarkSurface = Color.FromArgb(30, 41, 59);
        public static readonly Color HeaderDarkHover = Color.FromArgb(51, 65, 85);
        public static readonly Color HeaderDarkBorder = Color.FromArgb(71, 85, 105);

        public static readonly Color AppBg = Color.FromArgb(241, 245, 249);
        public static readonly Color CardBg = Color.White;
        public static readonly Color InputBg = Color.White;
        public static readonly Color SubtleSurface = Color.FromArgb(248, 250, 252);
        public static readonly Color AlternatingRowBg = Color.FromArgb(250, 252, 255);

        public static readonly Color BorderSubtle = Color.FromArgb(226, 232, 240);
        public static readonly Color BorderInput = Color.FromArgb(203, 213, 225);

        public static readonly Color TextPrimary = Color.FromArgb(15, 23, 42);
        public static readonly Color TextSecondary = Color.FromArgb(71, 85, 105);
        public static readonly Color TextMuted = Color.FromArgb(100, 116, 139);
        public static readonly Color TextOnDark = Color.FromArgb(248, 250, 252);
        public static readonly Color TextMutedOnDark = Color.FromArgb(148, 163, 184);

        public static readonly Color Emerald = Color.FromArgb(16, 185, 129);
        public static readonly Color EmeraldDark = Color.FromArgb(5, 150, 105);
        public static readonly Color EmeraldSoft = Color.FromArgb(209, 250, 229);
        public static readonly Color EmeraldText = Color.FromArgb(6, 95, 70);

        public static readonly Color Blue = Color.FromArgb(37, 99, 235);
        public static readonly Color BlueDark = Color.FromArgb(29, 78, 216);
        public static readonly Color BlueSoft = Color.FromArgb(219, 234, 254);
        public static readonly Color BlueText = Color.FromArgb(30, 64, 175);

        public static readonly Color Red = Color.FromArgb(220, 38, 38);
        public static readonly Color RedSoft = Color.FromArgb(254, 226, 226);
        public static readonly Color RedText = Color.FromArgb(153, 27, 27);

        public static readonly Color Amber = Color.FromArgb(217, 119, 6);
        public static readonly Color AmberSoft = Color.FromArgb(254, 243, 199);
        public static readonly Color AmberText = Color.FromArgb(146, 64, 14);

        public static readonly Color CodeBg = Color.FromArgb(15, 23, 42);
        public static readonly Color CodeHeaderBg = Color.FromArgb(30, 41, 59);
        public static readonly Color CodeText = Color.FromArgb(226, 232, 240);

        public static GraphicsPath CreateRoundedPath(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            if (radius <= 0)
            {
                path.AddRectangle(rect);
                return path;
            }

            var d = Math.Min(radius * 2, Math.Min(rect.Width, rect.Height));
            if (d <= 0)
            {
                path.AddRectangle(rect);
                return path;
            }

            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    /// <summary>
    /// Font dùng chung trong toàn bộ ứng dụng — tránh tạo lặp đối tượng Font GDI gây rò rỉ tài nguyên.
    /// </summary>
    public static class UiFonts
    {
        public static readonly Font BrandTitle = new("Segoe UI", 12.5f, FontStyle.Bold);
        public static readonly Font BrandLogo = new("Segoe UI", 10.5f, FontStyle.Bold);
        public static readonly Font BannerTitle = new("Segoe UI", 12f, FontStyle.Bold);
        public static readonly Font SectionTitle = new("Segoe UI Semibold", 10f);
        public static readonly Font PrimaryButton = new("Segoe UI", 10f, FontStyle.Bold);
        public static readonly Font Body = new("Segoe UI", 9.5f);
        public static readonly Font BodyMedium = new("Segoe UI", 9.25f);
        public static readonly Font BodySemiBold = new("Segoe UI Semibold", 9.5f);
        public static readonly Font LabelSemiBold = new("Segoe UI Semibold", 9f);
        public static readonly Font SmallSemiBold = new("Segoe UI Semibold", 8.5f);
        public static readonly Font Caption = new("Segoe UI", 8.5f);
        public static readonly Font Mono = new("Consolas", 9.25f);
        public static readonly Font MonoBold = new("Consolas", 9.25f, FontStyle.Bold);
        public static readonly Font MonoCode = new("Consolas", 9.5f);
        public static readonly Font MonoHeader = new("Consolas", 10f, FontStyle.Bold);
        public static readonly Font MonoBadge = new("Consolas", 8.5f, FontStyle.Bold);
    }

    /// <summary>
    /// Factory tạo các thành phần giao diện đồng nhất giữa các View.
    /// </summary>
    public static class UiFactory
    {
        public static TableLayoutPanel CreateTwoColumnWorkspace()
        {
            var columns = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                BackColor = UiPalette.AppBg,
                Margin = new Padding(0)
            };
            columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46));
            columns.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 14));
            columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54));
            columns.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            return columns;
        }

        public static Control CreateEndpointHeader(string method, string path, string description, Color badgeBg, Color badgeFg)
        {
            var box = new RoundedPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                CornerRadius = 10,
                FillColor = UiPalette.SubtleSurface,
                BorderColor = UiPalette.BorderSubtle,
                Padding = new Padding(12, 10, 12, 10),
                Margin = new Padding(0, 0, 0, 12)
            };

            var stack = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                ColumnCount = 1,
                BackColor = Color.Transparent
            };
            stack.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            var topLine = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent,
                Margin = new Padding(0, 0, 0, 4)
            };

            var methodBadge = new StatusBadge(method, badgeBg, badgeFg, UiFonts.MonoBadge)
            {
                Height = 22,
                Width = 56,
                CornerRadius = 6,
                Margin = new Padding(0, 1, 8, 0)
            };

            var lblPath = new Label
            {
                Text = path,
                AutoSize = true,
                ForeColor = UiPalette.TextPrimary,
                Font = UiFonts.MonoHeader,
                Padding = new Padding(0, 3, 0, 0)
            };

            topLine.Controls.Add(methodBadge);
            topLine.Controls.Add(lblPath);

            var lblDesc = new Label
            {
                Text = description,
                Dock = DockStyle.Top,
                AutoSize = true,
                UseMnemonic = false,
                MaximumSize = new Size(470, 0),
                ForeColor = UiPalette.TextSecondary,
                Font = UiFonts.Caption
            };

            stack.Controls.Add(topLine);
            stack.Controls.Add(lblDesc);
            box.Controls.Add(stack);
            return box;
        }

        public static Control CreateFieldCaption(string fieldName, string? hint = null)
        {
            var row = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent,
                Margin = new Padding(0, 4, 0, 3)
            };

            row.Controls.Add(new Label
            {
                Text = fieldName,
                AutoSize = true,
                ForeColor = UiPalette.TextPrimary,
                Font = UiFonts.LabelSemiBold,
                Margin = new Padding(0)
            });

            if (!string.IsNullOrWhiteSpace(hint))
            {
                row.Controls.Add(new Label
                {
                    Text = $"— {hint}",
                    AutoSize = true,
                    ForeColor = UiPalette.TextMuted,
                    Font = UiFonts.Caption,
                    Margin = new Padding(4, 1, 0, 0)
                });
            }

            return row;
        }

        public static ModernTextBox CreateFieldInput(
            string defaultValue,
            string placeholder,
            Color focusColor,
            bool multiline = false,
            int height = 36)
        {
            return new ModernTextBox(
                multiline: multiline,
                height: height,
                textFont: multiline ? UiFonts.Mono : UiFonts.Body)
            {
                Dock = DockStyle.Top,
                FocusBorderColor = focusColor,
                Text = defaultValue,
                PlaceholderText = placeholder,
                Margin = new Padding(0, 0, 0, 8)
            };
        }

        public static TableLayoutPanel CreateKeyValueTable((string Key, Label ValueLabel)[] rows)
        {
            var table = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = rows.Length,
                BackColor = UiPalette.CardBg,
                AutoScroll = true
            };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 132));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            for (var i = 0; i < rows.Length; i++)
            {
                table.RowStyles.Add(new RowStyle(SizeType.Absolute, 29));
                var rowBg = i % 2 == 0 ? UiPalette.SubtleSurface : UiPalette.CardBg;

                var lblKey = new Label
                {
                    Text = rows[i].Key,
                    Dock = DockStyle.Fill,
                    BackColor = rowBg,
                    ForeColor = UiPalette.TextSecondary,
                    Font = UiFonts.LabelSemiBold,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Padding = new Padding(8, 0, 4, 0),
                    Margin = new Padding(0)
                };

                rows[i].ValueLabel.BackColor = rowBg;
                rows[i].ValueLabel.Padding = new Padding(6, 0, 8, 0);
                rows[i].ValueLabel.Margin = new Padding(0);

                table.Controls.Add(lblKey, 0, i);
                table.Controls.Add(rows[i].ValueLabel, 1, i);
            }

            return table;
        }

        public static Label CreateValueCellLabel(bool bold = false) => new()
        {
            Text = "-",
            Dock = DockStyle.Fill,
            ForeColor = UiPalette.TextPrimary,
            Font = bold ? UiFonts.MonoBold : UiFonts.Mono,
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true
        };
    }
}
