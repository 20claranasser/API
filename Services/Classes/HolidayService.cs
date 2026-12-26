using ClinicManagementSystem.DTOs.Holidays;
using ClinicManagementSystem.Services.Interfaces;
using ClinicManagementSystem.Settings;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace ClinicManagementSystem.Services.Classes;

// Typed client: IHttpClientFactory injects an HttpClient with the BaseAddress and Timeout set in Program.cs
public class HolidayService(
    HttpClient httpClient,
    IOptions<HolidayApiSettings> options,
    ILogger<HolidayService> logger
    ) : IHolidayService
{
    private readonly HolidayApiSettings _settings = options.Value;

    public async Task<bool> IsPublicHolidayAsync(DateOnly date, CancellationToken ct = default)
    {
        // Fail open: if we can't know whether it's a holiday, the booking is allowed and a Warning is logged
        try
        {
            var response = await httpClient.GetAsync($"api/v4/Holidays/{_settings.CountryCode}/{date.Year}", ct);

            if (!response.IsSuccessStatusCode)
            {
                logger.LogWarning("Holiday API returned {StatusCode} - booking allowed", (int)response.StatusCode);
                return false;
            }

            var holidays = await response.Content.ReadFromJsonAsync<List<PublicHolidayDto>>(ct) ?? [];

            return holidays.Any(H => H.Date == date && (H.HolidayTypes?.Contains("Public") ?? true));
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            logger.LogWarning(ex, "Holiday API unavailable - booking allowed");
            return false;
        }
        catch (JsonException ex)
        {
            logger.LogWarning(ex, "Holiday API returned unexpected JSON - booking allowed");
            return false;
        }
    }
}
