using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading.Tasks;
using System.Windows.Forms;
using EidVerify.WinForms.Configuration;
using EidVerify.WinForms.Controls;
using EidVerify.WinForms.Services;
using EidVerify.WinForms.Theme;
using EidVerify.WinForms.Views;

namespace EidVerify.WinForms.Forms
{
    /// <summary>
    /// Shell chính chứa thanh Header, cấu hình kết nối (Base URL cố định + X-Api-Key) và thanh điều hướng 3 màn hình.
    /// </summary>
    public sealed class MainForm : Form
    {
        private readonly IEidApiClient _apiClient;

        private ModernTextBox _txtApiKey = null!;
        private RoundedButton _btnToggleKey = null!;
        private RoundedButton _btnCheckHealth = null!;
        private StatusBadge _badgeHealth = null!;
        private bool _showingApiKey;

        private RoundedButton _tabBtnMock = null!;
        private RoundedButton _tabBtnReal = null!;
        private RoundedButton _tabBtnHistory = null!;

        private MockVerifyView _mockView = null!;
        private RealRarVerifyView _realView = null!;
        private CallHistoryView _historyView = null!;
        private int _activeTabIndex;

        public MainForm(IEidApiClient apiClient)
        {
            _apiClient = apiClient;

            SuspendLayout();

            Text = "eID Verify Studio — Test API Mock & RAR Thật";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(1280, 840);
            MinimumSize = new Size(1060, 720);
            BackColor = UiPalette.AppBg;
            ForeColor = UiPalette.TextPrimary;
            Font = UiFonts.Body;
            DoubleBuffered = true;

            InitializeLayout();
            SelectTab(0);

            AutoScaleDimensions = new SizeF(96f, 96f);
            AutoScaleMode = AutoScaleMode.Dpi;
            ResumeLayout(performLayout: true);
        }

        private void InitializeLayout()
        {
            var brandBar = BuildBrandHeader();
            var connectionStrip = BuildConnectionStrip();
            var navBar = BuildNavigationBar();

            var viewHost = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UiPalette.AppBg,
                Padding = new Padding(18, 6, 18, 16)
            };

            _historyView = new CallHistoryView();
            _historyView.CountChanged += UpdateHistoryTabBadge;

            _mockView = new MockVerifyView(_apiClient, () => _txtApiKey.Text);
            _mockView.CallCompleted += _historyView.AddEntry;

            _realView = new RealRarVerifyView(_apiClient, () => _txtApiKey.Text);
            _realView.CallCompleted += _historyView.AddEntry;

            viewHost.Controls.Add(_historyView);
            viewHost.Controls.Add(_realView);
            viewHost.Controls.Add(_mockView);

            Controls.Add(viewHost);
            Controls.Add(navBar);
            Controls.Add(connectionStrip);
            Controls.Add(brandBar);
        }

        private Panel BuildBrandHeader()
        {
            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 76,
                BackColor = UiPalette.HeaderDark,
                Padding = new Padding(18, 12, 18, 12)
            };

            var leftFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Left,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = UiPalette.HeaderDark
            };

            var logoBox = CreateBrandLogo();

            var titleStack = new TableLayoutPanel
            {
                AutoSize = true,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = UiPalette.HeaderDark,
                Margin = new Padding(0, 1, 0, 0)
            };
            titleStack.Controls.Add(new Label
            {
                Text = "eID Verify Studio",
                AutoSize = true,
                UseMnemonic = false,
                ForeColor = UiPalette.TextOnDark,
                Font = UiFonts.BrandTitle,
                Margin = new Padding(0, 0, 0, 2)
            }, 0, 0);
            titleStack.Controls.Add(new Label
            {
                Text = "Kiểm thử API xác thực thẻ CCCD gắn chip — Mock & RAR Sandbox",
                AutoSize = true,
                UseMnemonic = false,
                ForeColor = UiPalette.TextMutedOnDark,
                Font = UiFonts.Caption,
                Margin = new Padding(0)
            }, 0, 1);

            leftFlow.Controls.Add(logoBox);
            leftFlow.Controls.Add(titleStack);

            var rightFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = UiPalette.HeaderDark,
                Padding = new Padding(0, 8, 0, 0)
            };

            _badgeHealth = new StatusBadge("● Chưa kiểm tra", UiPalette.HeaderDarkSurface, UiPalette.TextMutedOnDark)
            {
                Height = 34,
                Margin = new Padding(0, 1, 10, 0)
            };

            _btnCheckHealth = new RoundedButton
            {
                Text = "Kiểm tra /health",
                Size = new Size(156, 36),
                CornerRadius = 8,
                NormalColor = UiPalette.HeaderDarkSurface,
                HoverColor = UiPalette.HeaderDarkHover,
                BorderColor = UiPalette.HeaderDarkBorder,
                ForeColor = UiPalette.TextOnDark,
                Font = UiFonts.LabelSemiBold,
                Margin = new Padding(0)
            };
            _btnCheckHealth.Click += async (_, _) => await CheckHealthAsync();

            rightFlow.Controls.Add(_badgeHealth);
            rightFlow.Controls.Add(_btnCheckHealth);

            header.Controls.Add(rightFlow);
            header.Controls.Add(leftFlow);
            return header;
        }

        private static Panel CreateBrandLogo()
        {
            var logoBox = new Panel
            {
                Size = new Size(44, 44),
                BackColor = UiPalette.HeaderDark,
                Margin = new Padding(0, 3, 14, 0)
            };

            logoBox.Paint += (_, e) =>
            {
                var rect = new Rectangle(0, 0, logoBox.ClientSize.Width - 1, logoBox.ClientSize.Height - 1);
                if (rect.Width <= 0 || rect.Height <= 0)
                {
                    return;
                }

                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var path = UiPalette.CreateRoundedPath(rect, 11);
                using var brush = new LinearGradientBrush(
                    logoBox.ClientRectangle,
                    UiPalette.Emerald,
                    UiPalette.Blue,
                    45f);
                e.Graphics.FillPath(brush, path);
                TextRenderer.DrawText(
                    e.Graphics,
                    "eID",
                    UiFonts.BrandLogo,
                    logoBox.ClientRectangle,
                    Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            };

            return logoBox;
        }

        private Panel BuildConnectionStrip()
        {
            var strip = new Panel
            {
                Dock = DockStyle.Top,
                Height = 84,
                BackColor = UiPalette.CardBg,
                Padding = new Padding(18, 10, 18, 12)
            };

            var bottomLine = new Panel { Dock = DockStyle.Bottom, Height = 1, BackColor = UiPalette.BorderSubtle };

            var grid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 2,
                Margin = new Padding(0)
            };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12));
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            grid.Controls.Add(CreateStripCaption("Base URL máy chủ API"), 0, 0);
            grid.Controls.Add(CreateStripCaption("Header X-Api-Key(Token) : emquangpromax"), 1, 0);

            var urlBox = new RoundedPanel
            {
                Dock = DockStyle.Fill,
                CornerRadius = 8,
                FillColor = UiPalette.SubtleSurface,
                BorderColor = UiPalette.BorderSubtle,
                Padding = new Padding(12, 0, 10, 0),
                Margin = new Padding(0, 3, 14, 0)
            };
            urlBox.Controls.Add(new Label
            {
                Text = AppConfig.BaseUrl,
                Dock = DockStyle.Fill,
                ForeColor = UiPalette.TextPrimary,
                BackColor = Color.Transparent,
                Font = UiFonts.MonoHeader,
                TextAlign = ContentAlignment.MiddleLeft
            });

            _txtApiKey = new ModernTextBox(multiline: false, height: 34)
            {
                Dock = DockStyle.Fill,
                PlaceholderText = "Nhập EID_API_KEY (nếu bật)...",
                UseSystemPasswordChar = true,
                Margin = new Padding(0, 3, 10, 0)
            };

            _btnToggleKey = new RoundedButton
            {
                Text = "Hiện key",
                Dock = DockStyle.Fill,
                CornerRadius = 8,
                NormalColor = UiPalette.SubtleSurface,
                HoverColor = UiPalette.BorderSubtle,
                BorderColor = UiPalette.BorderInput,
                ForeColor = UiPalette.TextSecondary,
                Font = UiFonts.SmallSemiBold,
                Margin = new Padding(0, 3, 0, 0)
            };
            _btnToggleKey.Click += (_, _) => ToggleApiKeyVisibility();

            grid.Controls.Add(urlBox, 0, 1);
            grid.Controls.Add(_txtApiKey, 1, 1);
            grid.Controls.Add(_btnToggleKey, 2, 1);

            strip.Controls.Add(grid);
            strip.Controls.Add(bottomLine);
            return strip;
        }

        private Panel BuildNavigationBar()
        {
            var bar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 56,
                BackColor = UiPalette.AppBg,
                Padding = new Padding(18, 12, 18, 4)
            };

            var flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent
            };

            _tabBtnMock = CreateNavTabButton("1. Gọi API Mock  (/verify/mock)", 250, () => SelectTab(0));
            _tabBtnReal = CreateNavTabButton("2. Gọi API Thật gửi RAR  (/verify)", 265, () => SelectTab(1));
            _tabBtnHistory = CreateNavTabButton("3. Lịch sử test (0)", 185, () => SelectTab(2));

            flow.Controls.Add(_tabBtnMock);
            flow.Controls.Add(_tabBtnReal);
            flow.Controls.Add(_tabBtnHistory);

            bar.Controls.Add(flow);
            return bar;
        }

        private void SelectTab(int index)
        {
            _activeTabIndex = index;

            _mockView.Visible = index == 0;
            _realView.Visible = index == 1;
            _historyView.Visible = index == 2;

            StyleNavTab(_tabBtnMock, index == 0, UiPalette.EmeraldDark, UiPalette.Emerald);
            StyleNavTab(_tabBtnReal, index == 1, UiPalette.Blue, UiPalette.BlueDark);
            StyleNavTab(_tabBtnHistory, index == 2, UiPalette.HeaderDark, UiPalette.HeaderDarkSurface);
        }

        private void UpdateHistoryTabBadge(int count)
        {
            _tabBtnHistory.Text = $"3. Lịch sử test ({count})";
            var measured = TextRenderer.MeasureText(_tabBtnHistory.Text, _tabBtnHistory.Font).Width + 36;
            _tabBtnHistory.Width = Math.Max(185, measured);
            SelectTab(_activeTabIndex);
        }

        private void ToggleApiKeyVisibility()
        {
            _showingApiKey = !_showingApiKey;
            _txtApiKey.UseSystemPasswordChar = !_showingApiKey;
            _btnToggleKey.Text = _showingApiKey ? "Ẩn key" : "Hiện key";
        }

        private async Task CheckHealthAsync()
        {
            _btnCheckHealth.Enabled = false;
            _badgeHealth.SetState("● Đang kiểm tra...", UiPalette.HeaderDarkSurface, UiPalette.TextMutedOnDark);

            try
            {
                var result = await _apiClient.CheckHealthAsync(AppConfig.BaseUrl);
                if (result.IsHealthy)
                {
                    _badgeHealth.SetState($"● {result.Body} • {result.ElapsedMs} ms", UiPalette.EmeraldSoft, UiPalette.EmeraldText);
                }
                else if (result.StatusCode is not null)
                {
                    _badgeHealth.SetState($"● HTTP {result.StatusCode} • {result.ElapsedMs} ms", UiPalette.RedSoft, UiPalette.RedText);
                }
                else
                {
                    _badgeHealth.SetState("● Mất kết nối", UiPalette.RedSoft, UiPalette.RedText);
                    MessageBox.Show(
                        this,
                        $"Không kết nối được tới {AppConfig.BaseUrl}:\n{result.ErrorMessage}",
                        "Lỗi kiểm tra /health",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            finally
            {
                _btnCheckHealth.Enabled = true;
            }
        }

        private static Label CreateStripCaption(string text) => new()
        {
            Text = text,
            AutoSize = true,
            ForeColor = UiPalette.TextSecondary,
            Font = UiFonts.SmallSemiBold,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.BottomLeft
        };

        private static RoundedButton CreateNavTabButton(string text, int minWidth, Action onClick)
        {
            var measured = TextRenderer.MeasureText(text, UiFonts.BodySemiBold).Width + 36;
            var btn = new RoundedButton
            {
                Text = text,
                Size = new Size(Math.Max(minWidth, measured), 38),
                CornerRadius = 9,
                Font = UiFonts.BodySemiBold,
                Margin = new Padding(0, 0, 10, 0)
            };
            btn.Click += (_, _) => onClick();
            return btn;
        }

        private static void StyleNavTab(RoundedButton btn, bool active, Color activeColor, Color activeHover)
        {
            if (active)
            {
                btn.NormalColor = activeColor;
                btn.HoverColor = activeHover;
                btn.BorderColor = Color.Transparent;
                btn.ForeColor = Color.White;
            }
            else
            {
                btn.NormalColor = UiPalette.CardBg;
                btn.HoverColor = UiPalette.SubtleSurface;
                btn.BorderColor = UiPalette.BorderSubtle;
                btn.ForeColor = UiPalette.TextSecondary;
            }

            btn.Invalidate();
        }
    }
}
