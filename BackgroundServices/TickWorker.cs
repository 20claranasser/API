using ClinicManagementSystem.Repositories.Interfaces;

namespace ClinicManagementSystem.BackgroundServices;

// First try, before Hangfire: a small loop that starts and stops with the app.
// A hosted service is a singleton, so it can't inject the (scoped) repository in the constructor.
// It keeps only the IServiceScopeFactory and opens a new scope for each run.
public class TickWorker(IServiceScopeFactory scopeFactory, ILogger<TickWorker> logger) : BackgroundService
{
    private static readonly TimeSpan Period = TimeSpan.FromSeconds(5);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(Period);
        var tick = 0;

        try
        {
            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                tick++;
                await RunOnceAsync(tick, stoppingToken);
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            logger.LogInformation("TickWorker stopped after {Tick} ticks", tick);
        }
    }

    private async Task RunOnceAsync(int tick, CancellationToken ct)
    {
        // An exception that leaves ExecuteAsync stops the whole app, so one failed run is only logged
        try
        {
            using var scope = scopeFactory.CreateScope();
            var repository = scope.ServiceProvider.GetRequiredService<IAppointmentRepository>();

            var missed = await repository.CountMissedAsync(DateTime.Now, ct);
            logger.LogInformation("Tick {Tick}: {Count} missed appointments waiting for the No-Show job", tick, missed);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Tick {Tick} failed", tick);
        }
    }
}
