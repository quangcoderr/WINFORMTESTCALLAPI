using System.Drawing;
using System.Windows.Forms;
using EidVerify.WinForms.Theme;

namespace EidVerify.WinForms.Controls
{
    /// <summary>
    /// Khung xem JSON nền tối (giống Postman / VS Code) hỗ trợ chế độ 2 tab Response/Request hoặc 1 tiêu đề cố định.
    /// </summary>
    public sealed class JsonCodeViewer : RoundedPanel
    {
        private const string EmptyPlaceholder = "// Chưa có dữ liệu JSON";

        private readonly RoundedButton _btnResponseTab;
        private readonly RoundedButton _btnRequestTab;
        private readonly RoundedButton _btnCopy;
        private readonly TextBox _codeBox;
        private readonly Timer _copyResetTimer;
        private readonly bool _dualMode;

        private string _responseJson = string.Empty;
        private string _requestJson = string.Empty;
        private bool _showingResponse = true;

        public JsonCodeViewer(bool dualMode = true, string singleTitle = "JSON")
        {
            _dualMode = dualMode;
            CornerRadius = 12;
            FillColor = UiPalette.CodeBg;
            BorderColor = UiPalette.HeaderDarkHover;
            BorderThickness = 1;
            Padding = new Padding(1);

            _copyResetTimer = new Timer { Interval = 1400 };

            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 40,
                BackColor = UiPalette.CodeHeaderBg,
                Padding = new Padding(10, 6, 10, 6)
            };

            var lblSingleTitle = new Label
            {
                Text = singleTitle,
                AutoSize = true,
                ForeColor = UiPalette.TextOnDark,
                Font = UiFonts.LabelSemiBold,
                Dock = DockStyle.Left,
                TextAlign = ContentAlignment.MiddleLeft,
                Visible = !dualMode
            };

            var tabFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Left,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent,
                Visible = dualMode
            };

            _btnResponseTab = new RoundedButton
            {
                Text = "Response JSON",
                Size = new Size(122, 27),
                CornerRadius = 6,
                Font = UiFonts.SmallSemiBold,
                Margin = new Padding(0, 0, 6, 0)
            };
            _btnResponseTab.Click += (_, _) => SwitchMode(showResponse: true);

            _btnRequestTab = new RoundedButton
            {
                Text = "Request JSON",
                Size = new Size(116, 27),
                CornerRadius = 6,
                Font = UiFonts.SmallSemiBold,
                Margin = new Padding(0)
            };
            _btnRequestTab.Click += (_, _) => SwitchMode(showResponse: false);

            tabFlow.Controls.Add(_btnResponseTab);
            tabFlow.Controls.Add(_btnRequestTab);

            _btnCopy = new RoundedButton
            {
                Text = "Copy JSON",
                Dock = DockStyle.Right,
                Width = 92,
                CornerRadius = 6,
                NormalColor = UiPalette.HeaderDarkHover,
                HoverColor = UiPalette.HeaderDarkBorder,
                ForeColor = UiPalette.TextOnDark,
                Font = UiFonts.SmallSemiBold
            };
            _btnCopy.Click += (_, _) => CopyCurrentText();
            _copyResetTimer.Tick += (_, _) =>
            {
                _copyResetTimer.Stop();
                _btnCopy.Text = "Copy JSON";
            };

            header.Controls.Add(tabFlow);
            header.Controls.Add(lblSingleTitle);
            header.Controls.Add(_btnCopy);

            var bodyHost = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UiPalette.CodeBg,
                Padding = new Padding(10, 8, 6, 8)
            };

            _codeBox = new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = true,
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                ScrollBars = ScrollBars.Vertical,
                WordWrap = true,
                BackColor = UiPalette.CodeBg,
                ForeColor = UiPalette.CodeText,
                Font = UiFonts.MonoCode,
                Text = EmptyPlaceholder
            };

            bodyHost.Controls.Add(_codeBox);

            Controls.Add(bodyHost);
            Controls.Add(header);

            SwitchMode(showResponse: true);
        }

        public void SetJson(string requestJson, string responseJson)
        {
            _requestJson = requestJson;
            _responseJson = responseJson;
            RefreshDisplayedText();
        }

        public void SetSingleText(string json)
        {
            _responseJson = json;
            _codeBox.Text = string.IsNullOrWhiteSpace(json) ? EmptyPlaceholder : json;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _copyResetTimer.Stop();
                _copyResetTimer.Dispose();
            }

            base.Dispose(disposing);
        }

        private void SwitchMode(bool showResponse)
        {
            _showingResponse = showResponse;
            if (_dualMode)
            {
                StyleModeTab(_btnResponseTab, showResponse);
                StyleModeTab(_btnRequestTab, !showResponse);
            }

            RefreshDisplayedText();
        }

        private static void StyleModeTab(RoundedButton btn, bool active)
        {
            btn.NormalColor = active ? UiPalette.Blue : Color.Transparent;
            btn.HoverColor = active ? UiPalette.BlueDark : UiPalette.HeaderDarkHover;
            btn.ForeColor = active ? Color.White : UiPalette.TextMutedOnDark;
            btn.Invalidate();
        }

        private void RefreshDisplayedText()
        {
            var text = _showingResponse ? _responseJson : _requestJson;
            _codeBox.Text = string.IsNullOrWhiteSpace(text) ? EmptyPlaceholder : text;
        }

        private void CopyCurrentText()
        {
            if (string.IsNullOrWhiteSpace(_codeBox.Text))
            {
                return;
            }

            try
            {
                Clipboard.SetText(_codeBox.Text);
                _copyResetTimer.Stop();
                _btnCopy.Text = "Đã copy ✓";
                _copyResetTimer.Start();
            }
            catch
            {
                // Ignore transient Windows clipboard lock
            }
        }
    }
}
