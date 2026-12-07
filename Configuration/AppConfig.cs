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
            new("Thẻ hợp lệ  (001099000000 → exitcode 0, true)", "001099000000"),
            new("Sai số CCCD  (001099000001 → exitcode 1, false)", "001099000001"),
            new("Sai địa chỉ  (001099000004 → exitcode 4, false)", "001099000004"),
            new("Sai chứng thư số  (001099000006 → exitcode 6, false)", "001099000006"),
            new("exitcode 0 nhưng result=false  (001099000010)", "001099000010"),
            new("Lỗi validate < 12 số  (12345 → HTTP 400)", "12345")
        };
    }
}
