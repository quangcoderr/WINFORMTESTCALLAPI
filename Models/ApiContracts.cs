using System;
using System.Text.Json.Serialization;

namespace EidVerify.WinForms.Models
{
    /// <summary>
    /// Body gửi vào POST /api/v1/eid/verify/mock (đúng 5 trường body snake_case theo tài liệu RAR).
    /// </summary>
    public sealed record MockVerifyRequest(
        [property: JsonPropertyName("id_card")] string IdCard,
        [property: JsonPropertyName("dscert")] string Dscert,
        [property: JsonPropertyName("authentication_location")] string? AuthenticationLocation,
        [property: JsonPropertyName("authentication_purpose")] string? AuthenticationPurpose,
        [property: JsonPropertyName("authentication_source")] string? AuthenticationSource);

    /// <summary>
    /// Phản hồi từ POST /api/v1/eid/verify/mock (đúng 5 trường chuẩn "responds" của RAR).
    /// </summary>
    public sealed record MockVerifyResponse(
        [property: JsonPropertyName("responseId")] string ResponseId,
        [property: JsonPropertyName("exitcode")] int ExitCode,
        [property: JsonPropertyName("result")] bool Result,
        [property: JsonPropertyName("message")] string Message,
        [property: JsonPropertyName("time")] long Time);

    /// <summary>
    /// Body gửi vào POST /api/v1/eid/verify (chỉ gồm đúng 6 trường dữ liệu theo tài liệu RAR:
    /// 5 trường body + diaChi để Backend đưa lên HTTP Header dia_chi và ký RSA).
    /// </summary>
    public sealed record RealVerifyRequest(
        [property: JsonPropertyName("idCard")] string IdCard,
        [property: JsonPropertyName("dscert")] string Dscert,
        [property: JsonPropertyName("diaChi")] string? DiaChi,
        [property: JsonPropertyName("authenticationLocation")] string? AuthenticationLocation,
        [property: JsonPropertyName("authenticationPurpose")] string? AuthenticationPurpose,
        [property: JsonPropertyName("authenticationSource")] string? AuthenticationSource);

    /// <summary>
    /// Phản hồi chuẩn từ POST /api/v1/eid/verify.
    /// </summary>
    public sealed record RealVerifyResponse(
        [property: JsonPropertyName("correlationId")] string? CorrelationId,
        [property: JsonPropertyName("requestId")] string? RequestId,
        [property: JsonPropertyName("responseId")] string? ResponseId,
        [property: JsonPropertyName("isValid")] bool IsValid,
        [property: JsonPropertyName("status")] string? Status,
        [property: JsonPropertyName("message")] string? Message,
        [property: JsonPropertyName("exitCode")] int? ExitCode,
        [property: JsonPropertyName("verifiedAtUtc")] DateTimeOffset? VerifiedAtUtc);

    public sealed record HealthCheckResult(
        bool IsHealthy,
        int? StatusCode,
        long ElapsedMs,
        string Body,
        string? ErrorMessage);

    public sealed record ApiCallResult<TResponse>(
        string EndpointUrl,
        string RequestJson,
        int? HttpStatusCode,
        string? HttpReasonPhrase,
        long ElapsedMs,
        string ResponseJson,
        TResponse? ParsedResponse,
        bool IsTransportError,
        string? TransportErrorMessage);

    public sealed record CallHistoryItem(
        DateTimeOffset TimestampLocal,
        string Mode,
        string EndpointUrl,
        string MaskedIdCard,
        string HttpStatusText,
        string OutcomeSummary,
        long ElapsedMs,
        string RequestJson,
        string ResponseJson);
}
