using System;
using System.Threading;
using System.Threading.Tasks;
using EidVerify.WinForms.Models;

namespace EidVerify.WinForms.Services
{
    public interface IEidApiClient : IDisposable
    {
        Task<HealthCheckResult> CheckHealthAsync(string baseUrl, CancellationToken cancellationToken = default);

        Task<ApiCallResult<VerifyEidResponse>> VerifyMockAsync(
            string baseUrl,
            string? apiKey,
            MockVerifyRequest request,
            CancellationToken cancellationToken = default);

        Task<ApiCallResult<VerifyEidResponse>> VerifyRealRarAsync(
            string baseUrl,
            string? apiKey,
            RealVerifyRequest request,
            CancellationToken cancellationToken = default);
    }
}
