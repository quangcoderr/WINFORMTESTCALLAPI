using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using EidVerify.WinForms.Configuration;
using EidVerify.WinForms.Controls;
using EidVerify.WinForms.Models;
using EidVerify.WinForms.Services;
using EidVerify.WinForms.Theme;

namespace EidVerify.WinForms.Views
{
    /// <summary>
    /// Màn hình kiểm thử API Mock (POST /api/v1/eid/verify/mock — gửi 5 trường snake_case,
    /// nhận phản hồi và mã lỗi HTTP 200/429/502/503 giống hệt API chính /api/v1/eid/verify).
    /// </summary>
    public sealed class MockVerifyView : UserControl
    {
        private readonly IEidApiClient _apiClient;
        private readonly Func<string> _getApiKey;

        private ComboBox _cboPreset = null!;
        private ModernTextBox _txtIdCard = null!;
        private ModernTextBox _txtDscert = null!;
        private ModernTextBox _txtLocation = null!;
        private ModernTextBox _txtPurpose = null!;
        private ModernTextBox _txtSource = null!;
        private RoundedButton _btnSend = null!;

        private ResultBannerCard _banner = null!;
        private Label _lblStatus = null!;
        private Label _lblIsValid = null!;
        private Label _lblExitCode = null!;
        private Label _lblMessage = null!;
        private Label _lblRequestId = null!;
        private Label _lblResponseId = null!;
        private Label _lblVerifiedAt = null!;
        private JsonCodeViewer _jsonViewer = null!;

        public event Action<CallHistoryItem>? CallCompleted;

        public MockVerifyView(IEidApiClient apiClient, Func<string> getApiKey)
        {
            _apiClient = apiClient;
            _getApiKey = getApiKey;

            Dock = DockStyle.Fill;
            BackColor = UiPalette.AppBg;
            DoubleBuffered = true;

            BuildLayout();
        }

        private void BuildLayout()
        {
            var columns = UiFactory.CreateTwoColumnWorkspace();
            columns.Controls.Add(BuildInputCard(), 0, 0);
            columns.Controls.Add(BuildResultColumn(), 2, 0);
            Controls.Add(columns);
        }

        private Control BuildInputCard()
        {
            var card = new RoundedPanel { Dock = DockStyle.Fill, Padding = new Padding(16) };
            var scrollHost = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = UiPalette.CardBg };

            var form = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                ColumnCount = 1,
                BackColor = UiPalette.CardBg
            };
            form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            form.Controls.Add(UiFactory.CreateEndpointHeader(
                "POST",
                AppConfig.MockVerifyPath,
                "Gửi 5 trường body snake_case theo tài liệu RAR. Không gọi RAR thật, nhưng trả cùng cấu trúc & mã lỗi (200/429/502/503) giống API chính.",
                UiPalette.EmeraldSoft,
                UiPalette.EmeraldText));

            form.Controls.Add(UiFactory.CreateFieldCaption("Một số mock test nhanh (tự điền id_card)"));
            form.Controls.Add(BuildPresetSelector());

            form.Controls.Add(UiFactory.CreateFieldCaption("id_card *", "12 chữ số CCCD"));
            _txtIdCard = UiFactory.CreateFieldInput(AppConfig.DefaultIdCard, "Nhập 12 chữ số CCCD...", UiPalette.EmeraldDark);
            form.Controls.Add(_txtIdCard);

            form.Controls.Add(UiFactory.CreateFieldCaption("dscert *", "DS Certificate Base64 một dòng"));
            _txtDscert = UiFactory.CreateFieldInput(AppConfig.DefaultDscert, "Base64 DS Certificate 1 dòng...", UiPalette.EmeraldDark, multiline: true, height: 82);
            form.Controls.Add(_txtDscert);

            form.Controls.Add(UiFactory.CreateFieldCaption("authentication_location", "tùy chọn"));
            _txtLocation = UiFactory.CreateFieldInput(AppConfig.DefaultAuthLocation, "Địa điểm phát sinh yêu cầu...", UiPalette.EmeraldDark);
            form.Controls.Add(_txtLocation);

            form.Controls.Add(UiFactory.CreateFieldCaption("authentication_purpose", "tùy chọn"));
            _txtPurpose = UiFactory.CreateFieldInput(AppConfig.DefaultAuthPurpose, "Mục đích xác thực...", UiPalette.EmeraldDark);
            form.Controls.Add(_txtPurpose);

            form.Controls.Add(UiFactory.CreateFieldCaption("authentication_source", "tùy chọn"));
            _txtSource = UiFactory.CreateFieldInput(AppConfig.DefaultAuthSource, "Nguồn / kênh gọi...", UiPalette.EmeraldDark);
            form.Controls.Add(_txtSource);

            _btnSend = new RoundedButton
            {
                Text = $"Gửi API Mock   →   POST {AppConfig.MockVerifyPath}",
                Dock = DockStyle.Top,
                Height = 44,
                CornerRadius = 9,
                NormalColor = UiPalette.EmeraldDark,
                HoverColor = UiPalette.Emerald,
                ForeColor = Color.White,
                Font = UiFonts.PrimaryButton,
                Margin = new Padding(0, 12, 0, 4)
            };
            _btnSend.Click += async (_, _) => await SendRequestAsync();
            form.Controls.Add(_btnSend);

            scrollHost.Controls.Add(form);
            card.Controls.Add(scrollHost);
            return card;
        }

        private Control BuildPresetSelector()
        {
            var wrap = new RoundedPanel
            {
                Dock = DockStyle.Top,
                Height = 36,
                CornerRadius = 8,
                FillColor = UiPalette.SubtleSurface,
                BorderColor = UiPalette.BorderInput,
                Padding = new Padding(8, 5, 8, 3),
                Margin = new Padding(0, 0, 0, 10)
            };

            _cboPreset = new ComboBox
            {
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                BackColor = UiPalette.SubtleSurface,
                ForeColor = UiPalette.TextPrimary,
                Font = UiFonts.BodyMedium
            };

            foreach (var preset in AppConfig.MockPresets)
            {
                _cboPreset.Items.Add(preset.Label);
            }

            _cboPreset.SelectedIndex = 0;
            _cboPreset.SelectedIndexChanged += (_, _) =>
            {
                if (_cboPreset.SelectedIndex >= 0 && _cboPreset.SelectedIndex < AppConfig.MockPresets.Count)
                {
                    _txtIdCard.Text = AppConfig.MockPresets[_cboPreset.SelectedIndex].IdCard;
                }
            };

            wrap.Controls.Add(_cboPreset);
            return wrap;
        }

        private Control BuildResultColumn()
        {
            var stack = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = UiPalette.AppBg,
                Margin = new Padding(0)
            };
            stack.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            stack.RowStyles.Add(new RowStyle(SizeType.Absolute, 84));
            stack.RowStyles.Add(new RowStyle(SizeType.Absolute, 238));
            stack.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            _banner = new ResultBannerCard(
                "Sẵn sàng kiểm thử API Mock",
                "Chọn kịch bản lỗi/thành công bên trái để nhận phản hồi giống hệt API chính (/api/v1/eid/verify).");
            stack.Controls.Add(_banner, 0, 0);

            var summaryCard = new RoundedPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(14, 10, 14, 10),
                Margin = new Padding(0, 10, 0, 10)
            };

            _lblStatus = UiFactory.CreateValueCellLabel(bold: true);
            _lblIsValid = UiFactory.CreateValueCellLabel(bold: true);
            _lblExitCode = UiFactory.CreateValueCellLabel();
            _lblMessage = UiFactory.CreateValueCellLabel();
            _lblRequestId = UiFactory.CreateValueCellLabel();
            _lblResponseId = UiFactory.CreateValueCellLabel();
            _lblVerifiedAt = UiFactory.CreateValueCellLabel();

            summaryCard.Controls.Add(UiFactory.CreateKeyValueTable(new[]
            {
                ("status", _lblStatus),
                ("isValid", _lblIsValid),
                ("exitCode", _lblExitCode),
                ("message", _lblMessage),
                ("requestId", _lblRequestId),
                ("responseId", _lblResponseId),
                ("verifiedAtUtc", _lblVerifiedAt)
            }));
            stack.Controls.Add(summaryCard, 0, 1);

            _jsonViewer = new JsonCodeViewer(dualMode: true) { Dock = DockStyle.Fill, Margin = new Padding(0) };
            stack.Controls.Add(_jsonViewer, 0, 2);

            return stack;
        }

        private async Task SendRequestAsync()
        {
            _btnSend.Enabled = false;
            _banner.SetLoading("Đang gửi yêu cầu Mock...", $"POST {AppConfig.BaseUrl}{AppConfig.MockVerifyPath}");

            try
            {
                var request = new MockVerifyRequest(
                    IdCard: _txtIdCard.Text.Trim(),
                    Dscert: EidApiClient.NormalizeBase64SingleLine(_txtDscert.Text),
                    AuthenticationLocation: EidApiClient.NullIfWhiteSpace(_txtLocation.Text),
                    AuthenticationPurpose: EidApiClient.NullIfWhiteSpace(_txtPurpose.Text),
                    AuthenticationSource: EidApiClient.NullIfWhiteSpace(_txtSource.Text));

                var call = await _apiClient.VerifyMockAsync(AppConfig.BaseUrl, _getApiKey(), request);
                _jsonViewer.SetJson(call.RequestJson, call.ResponseJson);

                var outcomeSummary = RenderResult(call);
                CallCompleted?.Invoke(new CallHistoryItem(
                    TimestampLocal: DateTimeOffset.Now,
                    Mode: "MOCK",
                    EndpointUrl: call.EndpointUrl,
                    MaskedIdCard: EidApiClient.MaskIdCard(request.IdCard),
                    HttpStatusText: call.HttpStatusCode?.ToString() ?? "ERR",
                    OutcomeSummary: outcomeSummary,
                    ElapsedMs: call.ElapsedMs,
                    RequestJson: call.RequestJson,
                    ResponseJson: call.ResponseJson));
            }
            finally
            {
                _btnSend.Enabled = true;
            }
        }

        private string RenderResult(ApiCallResult<VerifyEidResponse> call)
        {
            if (call.IsTransportError)
            {
                _banner.SetError("Lỗi kết nối mạng", $"{call.TransportErrorMessage} • {call.ElapsedMs} ms", "NETWORK ERR");
                ClearFields();
                return "Lỗi mạng";
            }

            if (call.ParsedResponse is not null && !string.IsNullOrWhiteSpace(call.ParsedResponse.Status))
            {
                var data = call.ParsedResponse;
                Color statusColor;

                if (call.HttpStatusCode == 200 && data.IsValid)
                {
                    statusColor = UiPalette.EmeraldText;
                    _banner.SetSuccess(
                        $"✓  XÁC THỰC THÀNH CÔNG — {data.Status}",
                        $"exitCode = {data.ExitCode?.ToString() ?? "null"} • Thời gian phản hồi: {call.ElapsedMs} ms",
                        $"HTTP 200 • {call.ElapsedMs} ms");
                }
                else if (call.HttpStatusCode == 200)
                {
                    statusColor = UiPalette.AmberText;
                    _banner.SetWarning(
                        $"✕  THẺ KHÔNG HỢP LỆ — {data.Status}",
                        $"exitCode = {data.ExitCode?.ToString() ?? "null"} • Thời gian phản hồi: {call.ElapsedMs} ms",
                        $"HTTP 200 • {call.ElapsedMs} ms");
                }
                else
                {
                    statusColor = UiPalette.RedText;
                    _banner.SetError(
                        $"Lỗi {data.Status}",
                        $"{data.Message} • {call.ElapsedMs} ms",
                        $"HTTP {call.HttpStatusCode}");
                }

                _lblStatus.Text = data.Status ?? "-";
                _lblStatus.ForeColor = statusColor;
                _lblIsValid.Text = data.IsValid ? "true  (Hợp lệ)" : "false  (Không hợp lệ)";
                _lblIsValid.ForeColor = data.IsValid ? UiPalette.EmeraldText : statusColor;
                _lblExitCode.Text = data.ExitCode?.ToString() ?? "(ẩn / null)";
                _lblMessage.Text = data.Message ?? "-";
                _lblRequestId.Text = data.RequestId ?? "-";
                _lblResponseId.Text = data.ResponseId ?? "(null)";
                _lblVerifiedAt.Text = data.VerifiedAtUtc?
                    .ToOffset(AppConfig.VietnamUtcOffset)
                    .ToString("yyyy-MM-dd HH:mm:ss +07:00") ?? "-";

                return data.ExitCode is not null
                    ? $"{data.Status} (exitCode={data.ExitCode})"
                    : $"{data.Status} (HTTP {call.HttpStatusCode})";
            }

            _banner.SetError(
                $"Lỗi HTTP {call.HttpStatusCode} {call.HttpReasonPhrase}",
                $"Xem chi tiết tại tab Response JSON bên dưới • {call.ElapsedMs} ms",
                $"HTTP {call.HttpStatusCode}");
            ClearFields();
            return $"HTTP {call.HttpStatusCode}";
        }

        private void ClearFields()
        {
            _lblStatus.Text = "-";
            _lblStatus.ForeColor = UiPalette.TextPrimary;
            _lblIsValid.Text = "-";
            _lblIsValid.ForeColor = UiPalette.TextPrimary;
            _lblExitCode.Text = "-";
            _lblMessage.Text = "-";
            _lblRequestId.Text = "-";
            _lblResponseId.Text = "-";
            _lblVerifiedAt.Text = "-";
        }
    }
}
