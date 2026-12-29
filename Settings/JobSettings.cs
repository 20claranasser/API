namespace ClinicManagementSystem.Settings;

// Cron = Minute Hour DayOfMonth Month DayOfWeek
public class JobSettings
{
    public string NoShowCron { get; set; } = "0 21 * * *";
    public string ReminderCron { get; set; } = "0 9 * * *";
}
