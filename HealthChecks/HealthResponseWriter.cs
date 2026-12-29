using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace ClinicManagementSystem.HealthChecks;

public static class HealthResponseWriter
{
    // The default response is one word. This one also says which check failed, without exception details
    public static Task WriteAsync(HttpContext context, HealthReport report)
    {
        return context.Response.WriteAsJsonAsync(new
        {
            Status = report.Status.ToString(),
            Checks = report.Entries.Select(E => new
            {
                Name = E.Key,
                Status = E.Value.Status.ToString(),
                E.Value.Description
            })
        });
    }
}
