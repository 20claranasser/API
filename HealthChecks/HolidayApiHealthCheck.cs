using ClinicManagementSystem.Settings;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;

namespace ClinicManagementSystem.HealthChecks;

// Degraded, not Unhealthy: when the holiday API is down, bookings still work (fail open)
public class HolidayApiHealthCheck(HttpClient httpClient, IOptions<HolidayApiSettings> options) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken ct = default)
    {
        try
        {
            using var response = await httpClient.GetAsync(
                $"api/v4/Holidays/{options.Value.CountryCode}/{DateTime.Now.Year}", HttpCompletionOption.ResponseHeadersRead, ct);

            return response.IsSuccessStatusCode
                ? HealthCheckResult.Healthy("Holiday API is reachable")
                : HealthCheckResult.Degraded($"Holiday API returned {(int)response.StatusCode}");
        }
        catch (Exception ex) when (ex is HttpRequestException || (ex is TaskCanceledException && !ct.IsCancellationRequested))
        {
            return HealthCheckResult.Degraded("Holiday API is unreachable", ex);
        }
    }
}
