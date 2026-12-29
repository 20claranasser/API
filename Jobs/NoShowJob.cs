using ClinicManagementSystem.Repositories.Interfaces;

namespace ClinicManagementSystem.Jobs;

// Recurring job. Hangfire creates a new DI scope for each run, so the scoped repository is injected directly.
// Safe to run twice: the second run finds no Scheduled appointment that has ended and changes 0 rows.
public class NoShowJob(IAppointmentRepository appointmentRepository, ILogger<NoShowJob> logger)
{
    public async Task RunAsync(CancellationToken ct = default)
    {
        var count = await appointmentRepository.MarkNoShowsAsync(DateTime.Now, ct);
        logger.LogInformation("No-Show job: {Count} appointments marked as No-Show", count);
    }
}
