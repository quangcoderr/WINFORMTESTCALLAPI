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
    /// Màn hình gọi API thật đẩy lên RAR (POST /api/v1/eid/verify — đúng 6 trường dữ liệu theo tài liệu RAR).
    /// </summary>
    public sealed class RealRarVerifyView : UserControl
    {
        private readonly IEidApiClient _apiClient;
        private readonly Func<string> _getApiKey;

        private ModernTextBox _txtIdCard = null!;
        private ModernTextBox _txtDiaChi = null!;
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

        public RealRarVerifyView(IEidApiClient apiClient, Func<string> getApiKey)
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
                AppConfig.RealVerifyPath,
                "Đủ 6 trường dữ liệu theo tài liệu RAR. Backend tự nhấc diaChi lên Header dia_chi, ký RSA-SHA256 và gửi lên RAR.",
                UiPalette.BlueSoft,
                UiPalette.BlueText));

            form.Controls.Add(UiFactory.CreateFieldCaption("idCard *", "12 chữ số CCCD đã whitelist RAR"));
            _txtIdCard = UiFactory.CreateFieldInput(AppConfig.DefaultIdCard, "Nhập 12 chữ số CCCD thật...", UiPalette.Blue);
            form.Controls.Add(_txtIdCard);

            form.Controls.Add(UiFactory.CreateFieldCaption("diaChi *", "Tỉnh/TP thường trú trên CCCD → Header dia_chi"));
            _txtDiaChi = UiFactory.CreateFieldInput(AppConfig.DefaultDiaChi, "Ví dụ: Thành phố Hà Nội", UiPalette.Blue);
            form.Controls.Add(_txtDiaChi);

            form.Controls.Add(UiFactory.CreateFieldCaption("dscert *", "X.509 DS Cert Base64 một dòng"));
            _txtDscert = UiFactory.CreateFieldInput(AppConfig.DefaultDscert, "X.509 DS Cert Base64 1 dòng...", UiPalette.Blue, multiline: true, height: 88);
            form.Controls.Add(_txtDscert);

            form.Controls.Add(UiFactory.CreateFieldCaption("authenticationLocation", "tùy chọn → authentication_location"));
            _txtLocation = UiFactory.CreateFieldInput(AppConfig.DefaultAuthLocation, "Địa điểm phát sinh yêu cầu...", UiPalette.Blue);
            form.Controls.Add(_txtLocation);

            form.Controls.Add(UiFactory.CreateFieldCaption("authenticationPurpose", "tùy chọn → authentication_purpose"));
            _txtPurpose = UiFactory.CreateFieldInput(AppConfig.DefaultAuthPurpose, "Mục đích xác thực...", UiPalette.Blue);
            form.Controls.Add(_txtPurpose);

            form.Controls.Add(UiFactory.CreateFieldCaption("authenticationSource", "tùy chọn → authentication_source"));
            _txtSource = UiFactory.CreateFieldInput(AppConfig.DefaultAuthSource, "Nguồn / kênh gọi...", UiPalette.Blue);
            form.Controls.Add(_txtSource);

            _btnSend = new RoundedButton
            {
                Text = $"Gửi API Thật lên RAR   →   POST {AppConfig.RealVerifyPath}",
                Dock = DockStyle.Top,
                Height = 44,
                CornerRadius = 9,
                NormalColor = UiPalette.Blue,
                HoverColor = UiPalette.BlueDark,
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
                "Sẵn sàng gửi xác thực RAR thật",
                "Nhập đúng thông tin CCCD, diaChi và DS Cert rồi bấm nút gửi bên trái.");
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
            _banner.SetLoading("Đang ký RSA & gửi sang RAR...", $"POST {AppConfig.BaseUrl}{AppConfig.RealVerifyPath}");

            try
            {
                var request = new RealVerifyRequest(
                    IdCard: _txtIdCard.Text.Trim(),
                    Dscert: EidApiClient.NormalizeBase64SingleLine(_txtDscert.Text),
                    DiaChi: EidApiClient.NullIfWhiteSpace(_txtDiaChi.Text),
                    AuthenticationLocation: EidApiClient.NullIfWhiteSpace(_txtLocation.Text),
                    AuthenticationPurpose: EidApiClient.NullIfWhiteSpace(_txtPurpose.Text),
                    AuthenticationSource: EidApiClient.NullIfWhiteSpace(_txtSource.Text));

                var call = await _apiClient.VerifyRealRarAsync(AppConfig.BaseUrl, _getApiKey(), request);
                _jsonViewer.SetJson(call.RequestJson, call.ResponseJson);

                var outcomeSummary = RenderResult(call);
                CallCompleted?.Invoke(new CallHistoryItem(
                    TimestampLocal: DateTimeOffset.Now,
                    Mode: "RAR THẬT",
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
                        $"exitCode = {data.ExitCode?.ToString() ?? "null"} • Thời gian: {call.ElapsedMs} ms",
                        $"HTTP 200 • {call.ElapsedMs} ms");
                }
                else if (call.HttpStatusCode == 200)
                {
                    statusColor = UiPalette.AmberText;
                    _banner.SetWarning(
                        $"✕  THẺ KHÔNG HỢP LỆ — {data.Status}",
                        $"exitCode = {data.ExitCode?.ToString() ?? "null"} • Thời gian: {call.ElapsedMs} ms",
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

                return data.Status ?? $"HTTP {call.HttpStatusCode}";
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
