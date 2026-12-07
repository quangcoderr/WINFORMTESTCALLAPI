using System;
using System.Collections.Generic;

namespace EidVerify.WinForms.Configuration
{
    public sealed record MockScenarioPreset(string Label, string IdCard);

    /// <summary>
    /// Cấu hình tập trung cho ứng dụng kiểm thử WinForms (fix cứng Base URL và kịch bản mẫu).
    /// </summary>
    public static class AppConfig
    {
        public const string BaseUrl = "http://192.168.1.100:5080";
        public const string MockVerifyPath = "/api/v1/eid/verify/mock";
        public const string RealVerifyPath = "/api/v1/eid/verify";
        public const string HealthPath = "/health";

        public static readonly TimeSpan HttpTimeout = TimeSpan.FromSeconds(30);
        public static readonly TimeSpan VietnamUtcOffset = TimeSpan.FromHours(7);

        public const string DefaultIdCard = "001099000000";
        public const string DefaultDscert = "U0FNUExFX0RTQ0VSVF9NT0NL";
        public const string DefaultDiaChi = "Thành phố Hà Nội";
        public const string DefaultAuthLocation = "Chi nhánh Cầu Giấy, Hà Nội";
        public const string DefaultAuthPurpose = "mở tài khoản";
        public const string DefaultAuthSource = "app-winform";

        public static readonly IReadOnlyList<MockScenarioPreset> MockPresets = new MockScenarioPreset[]
        {
            new("Thẻ hợp lệ (001099000000 → HTTP 200 · VALID · exitCode 0)", "001099000000"),
            new("Sai số CCCD (001099000001 → HTTP 200 · INVALID_CARD · exitCode 1)", "001099000001"),
            new("Sai địa chỉ (001099000004 → HTTP 200 · INVALID_CARD · exitCode 4)", "001099000004"),
            new("Sai chứng thư số (001099000006 → HTTP 200 · INVALID_CARD · exitCode 6)", "001099000006"),
            new("exitCode 0 nhưng result=false (001099000010 → HTTP 200 · INVALID_CARD)", "001099000010"),
            new("Sai loại licenseID — exitcode 2 (001099000002 → HTTP 503 · ẩn exitCode)", "001099000002"),
            new("Sai device_type — exitcode 3 (001099000003 → HTTP 503 · ẩn exitCode)", "001099000003"),
            new("Sai vendor name — exitcode 5 (001099000005 → HTTP 503 · ẩn exitCode)", "001099000005"),
            new("Sai user — exitcode 7 (001099000007 → HTTP 503 · ẩn exitCode)", "001099000007"),
            new("Lỗi kiểm tra licenseID — exitcode 8 (001099000008 → HTTP 503 · ẩn exitCode)", "001099000008"),
            new("License hết hạn — exitcode 9 (001099000009 → HTTP 503 · ẩn exitCode)", "001099000009"),
            new("Lỗi kiểm tra user — exitcode 10 (001099000110 → HTTP 503 · ẩn exitCode)", "001099000110"),
            new("Thông tin user không hợp lệ — exitcode 11 (001099000011 → HTTP 503)", "001099000011"),
            new("Quá giới hạn tần suất RAR (001099000429 → HTTP 429 · RATE_LIMITED)", "001099000429"),
            new("Lỗi HSM / ký số (001099000500 → HTTP 503 · SERVICE_UNAVAILABLE)", "001099000500"),
            new("Mất kết nối VPN RAR (001099000502 → HTTP 503 · SERVICE_UNAVAILABLE)", "001099000502"),
            new("Quá thời gian chờ RAR (001099000504 → HTTP 503 · SERVICE_UNAVAILABLE)", "001099000504"),
            new("Chữ ký phản hồi RAR sai (001099000999 → HTTP 502 · SIGNATURE_VERIFICATION_FAILED)", "001099000999"),
            new("Lỗi validate < 12 số (12345 → HTTP 400 · Bad Request)", "12345")
        };
    }
}
