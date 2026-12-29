using ClinicManagementSystem.Contexts;
using ClinicManagementSystem.DataSeeding;
using ClinicManagementSystem.Jobs;
using ClinicManagementSystem.Settings;
using Hangfire;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace ClinicManagementSystem;

public static class ProgramExtensions
{
    public static async Task<WebApplication> MigrateAndSeedAsnyc(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();

        var dbContext = scope.ServiceProvider.GetRequiredService<ClinicDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<ClinicDbContext>>();

        var pendings = (await dbContext.Database.GetPendingMigrationsAsync()).ToList();

        if (pendings.Count > 0)
        {
            logger.LogInformation("Applying {Count} pending migrations", pendings.Count);
            await dbContext.Database.MigrateAsync();
        }

        var folderPath = Path.Combine(app.Environment.ContentRootPath, "DataSeeding", "Files");

        await ClinicDataSeeder.SeedAsync(dbContext, folderPath, logger);

        return app;
    }

    // AddOrUpdate uses the job id as a key, so a restart updates the same job and doesn't add a second one
    public static WebApplication ScheduleRecurringJobs(this WebApplication app)
    {
        var recurringJobs = app.Services.GetRequiredService<IRecurringJobManager>();
        var settings = app.Services.GetRequiredService<IOptions<JobSettings>>().Value;

        // The cron is read in UTC by default, but the appointments are saved in the clinic's local time
        var options = new RecurringJobOptions { TimeZone = TimeZoneInfo.Local };

        recurringJobs.AddOrUpdate<NoShowJob>("no-show",
            J => J.RunAsync(CancellationToken.None), settings.NoShowCron, options);

        recurringJobs.AddOrUpdate<AppointmentEmailJobs>("appointment-reminders",
            J => J.QueueRemindersAsync(CancellationToken.None), settings.ReminderCron, options);

        return app;
    }
}
