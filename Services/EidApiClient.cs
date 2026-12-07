using System;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using EidVerify.WinForms.Configuration;
using EidVerify.WinForms.Models;

namespace EidVerify.WinForms.Services
{
    public sealed class EidApiClient : IEidApiClient
    {
        private static readonly JsonSerializerOptions RequestJsonOptions = new()
        {
            WriteIndented = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        private static readonly JsonSerializerOptions ResponseJsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        private static readonly JsonSerializerOptions PrettyPrintOptions = new()
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        private readonly HttpClient _httpClient;

        public EidApiClient()
        {
            var handler = new SocketsHttpHandler
            {
                RequestHeaderEncodingSelector = (_, _) => Encoding.UTF8
            };

            _httpClient = new HttpClient(handler)
            {
                Timeout = AppConfig.HttpTimeout
            };
        }

        public async Task<HealthCheckResult> CheckHealthAsync(string baseUrl, CancellationToken cancellationToken = default)
        {
            var url = CombineUrl(baseUrl, AppConfig.HealthPath);
            var sw = Stopwatch.StartNew();

            try
            {
                using var response = await _httpClient.GetAsync(url, cancellationToken);
                var body = (await response.Content.ReadAsStringAsync(cancellationToken)).Trim();
                sw.Stop();

                return new HealthCheckResult(
                    IsHealthy: response.IsSuccessStatusCode,
                    StatusCode: (int)response.StatusCode,
                    ElapsedMs: sw.ElapsedMilliseconds,
                    Body: body,
                    ErrorMessage: null);
            }
            catch (Exception ex)
            {
                sw.Stop();
                return new HealthCheckResult(
                    IsHealthy: false,
                    StatusCode: null,
                    ElapsedMs: sw.ElapsedMilliseconds,
                    Body: string.Empty,
                    ErrorMessage: ex.Message);
            }
        }

        public Task<ApiCallResult<MockVerifyResponse>> VerifyMockAsync(
            string baseUrl,
            string? apiKey,
            MockVerifyRequest request,
            CancellationToken cancellationToken = default)
        {
            return PostJsonAsync<MockVerifyRequest, MockVerifyResponse>(
                CombineUrl(baseUrl, AppConfig.MockVerifyPath),
                apiKey,
                request,
                cancellationToken);
        }

        public Task<ApiCallResult<RealVerifyResponse>> VerifyRealRarAsync(
            string baseUrl,
            string? apiKey,
            RealVerifyRequest request,
            CancellationToken cancellationToken = default)
        {
            return PostJsonAsync<RealVerifyRequest, RealVerifyResponse>(
                CombineUrl(baseUrl, AppConfig.RealVerifyPath),
                apiKey,
                request,
                cancellationToken);
        }

        private async Task<ApiCallResult<TResponse>> PostJsonAsync<TRequest, TResponse>(
            string url,
            string? apiKey,
            TRequest payload,
            CancellationToken cancellationToken)
        {
            var requestJson = JsonSerializer.Serialize(payload, RequestJsonOptions);
            var sw = Stopwatch.StartNew();

            try
            {
                using var httpRequest = new HttpRequestMessage(HttpMethod.Post, url)
                {
                    Content = new StringContent(requestJson, Encoding.UTF8, "application/json")
                };

                httpRequest.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                if (!string.IsNullOrWhiteSpace(apiKey))
                {
                    httpRequest.Headers.TryAddWithoutValidation("X-Api-Key", apiKey.Trim());
                }

                using var httpResponse = await _httpClient.SendAsync(httpRequest, cancellationToken);
                var rawBody = await httpResponse.Content.ReadAsStringAsync(cancellationToken);
                sw.Stop();

                return new ApiCallResult<TResponse>(
                    EndpointUrl: url,
                    RequestJson: requestJson,
                    HttpStatusCode: (int)httpResponse.StatusCode,
                    HttpReasonPhrase: httpResponse.ReasonPhrase,
                    ElapsedMs: sw.ElapsedMilliseconds,
                    ResponseJson: TryPrettyPrintJson(rawBody),
                    ParsedResponse: TryDeserialize<TResponse>(rawBody),
                    IsTransportError: false,
                    TransportErrorMessage: null);
            }
            catch (Exception ex)
            {
                sw.Stop();
                return new ApiCallResult<TResponse>(
                    EndpointUrl: url,
                    RequestJson: requestJson,
                    HttpStatusCode: null,
                    HttpReasonPhrase: null,
                    ElapsedMs: sw.ElapsedMilliseconds,
                    ResponseJson: ex.ToString(),
                    ParsedResponse: default,
                    IsTransportError: true,
                    TransportErrorMessage: ex.Message);
            }
        }

        public static string NormalizeBase64SingleLine(string? input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return string.Empty;
            }

            var lines = input
                .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(line => line.Trim())
                .Where(line => !line.StartsWith("-----BEGIN", StringComparison.OrdinalIgnoreCase)
                            && !line.StartsWith("-----END", StringComparison.OrdinalIgnoreCase));

            return string.Concat(lines).Replace(" ", string.Empty).Replace("\t", string.Empty);
        }

        public static string MaskIdCard(string? idCard)
        {
            if (string.IsNullOrWhiteSpace(idCard))
            {
                return "(trống)";
            }

            var trimmed = idCard.Trim();
            return trimmed.Length < 8
                ? new string('*', trimmed.Length)
                : $"{trimmed[..4]}****{trimmed[^4..]}";
        }

        public static string FormatUnixTimeVn(long unixSeconds)
        {
            if (unixSeconds <= 0)
            {
                return unixSeconds.ToString();
            }

            var vnTime = DateTimeOffset.FromUnixTimeSeconds(unixSeconds).ToOffset(AppConfig.VietnamUtcOffset);
            return $"{unixSeconds}  ({vnTime:yyyy-MM-dd HH:mm:ss} GMT+7)";
        }

        public static string? NullIfWhiteSpace(string? value) =>
            string.IsNullOrWhiteSpace(value) ? null : value.Trim();

        private static string CombineUrl(string baseUrl, string path)
        {
            var normalizedBase = string.IsNullOrWhiteSpace(baseUrl)
                ? AppConfig.BaseUrl
                : baseUrl.Trim().TrimEnd('/');

            if (!normalizedBase.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
                && !normalizedBase.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                normalizedBase = "http://" + normalizedBase;
            }

            return normalizedBase + path;
        }

        private static T? TryDeserialize<T>(string rawBody)
        {
            if (string.IsNullOrWhiteSpace(rawBody))
            {
                return default;
            }

            try
            {
                return JsonSerializer.Deserialize<T>(rawBody, ResponseJsonOptions);
            }
            catch (JsonException)
            {
                return default;
            }
        }

        private static string TryPrettyPrintJson(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
            {
                return "(empty body)";
            }

            try
            {
                using var doc = JsonDocument.Parse(raw);
                return JsonSerializer.Serialize(doc.RootElement, PrettyPrintOptions);
            }
            catch (JsonException)
            {
                return raw;
            }
        }

        public void Dispose() => _httpClient.Dispose();
    }
}
