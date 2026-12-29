using ClinicManagementSystem.Entities;
using ClinicManagementSystem.Entities.Enums;
using ClinicManagementSystem.Repositories.Interfaces;
using ClinicManagementSystem.Services.Interfaces;
using Hangfire;
using System.Net;

namespace ClinicManagementSystem.Jobs;

// A failed send throws, then Hangfire retries the job (3 times). The booking request finished long before that.
public class AppointmentEmailJobs(
    IAppointmentRepository appointmentRepository,
    IEmailService emailService,
    IBackgroundJobClient backgroundJobClient,
    ILogger<AppointmentEmailJobs> logger
    )
{
    // Fire-and-forget: enqueued by AppointmentService after a successful booking
    [AutomaticRetry(Attempts = 3)]
    public async Task SendConfirmationAsync(int appointmentId, CancellationToken ct = default)
    {
        var appointment = await GetAppointmentToEmailAsync(appointmentId, ct);
        if (appointment is null) return;

        await emailService.SendAsync(appointment.Patient.Email!, "Your appointment is confirmed",
            BuildBody(appointment, "Your appointment is confirmed."), ct);

        logger.LogInformation("Confirmation email sent for appointment {AppointmentId}", appointmentId);
    }

    // Recurring (ReminderCron): finds tomorrow's appointments and enqueues one job per reminder,
    // so one bad email address doesn't stop the others
    public async Task QueueRemindersAsync(CancellationToken ct = default)
    {
        var tomorrow = DateOnly.FromDateTime(DateTime.Now).AddDays(1);
        var ids = await appointmentRepository.GetIdsWithoutReminderAsync(tomorrow, ct);

        foreach (var id in ids)
            backgroundJobClient.Enqueue<AppointmentEmailJobs>(J => J.SendReminderAsync(id, CancellationToken.None));

        logger.LogInformation("Queued {Count} reminders for {Date}", ids.Count, tomorrow);
    }

    // The lock is per appointment: if the same reminder was queued twice, the second one waits,
    // then sees ReminderSentAt and stops
    [AutomaticRetry(Attempts = 3)]
    [DisableConcurrentExecution("appointment-reminder:{0}", 60)]
    public async Task SendReminderAsync(int appointmentId, CancellationToken ct = default)
    {
        var appointment = await GetAppointmentToEmailAsync(appointmentId, ct);
        if (appointment is null) return;

        if (appointment.ReminderSentAt is not null)
        {
            logger.LogInformation("Reminder for appointment {AppointmentId} was already sent", appointmentId);
            return;
        }

        await emailService.SendAsync(appointment.Patient.Email!, "Appointment reminder",
            BuildBody(appointment, "This is a reminder of your appointment."), ct);

        // The email is out: save that even if the app is stopping, or the patient gets it twice
        await appointmentRepository.MarkReminderSentAsync(appointmentId, DateTime.UtcNow, CancellationToken.None);

        logger.LogInformation("Reminder email sent for appointment {AppointmentId}", appointmentId);
    }

    // The job runs later than the booking, so the appointment is read again:
    // it may be cancelled or already started, and the patient's email is optional
    private async Task<Appointment?> GetAppointmentToEmailAsync(int appointmentId, CancellationToken ct)
    {
        var appointment = await appointmentRepository.GetByIdWithDetailsAsync(appointmentId, ct);

        if (appointment is null || appointment.Status != AppointmentStatus.Scheduled || appointment.StartTime <= DateTime.Now)
        {
            logger.LogInformation("No email for appointment {AppointmentId}: it is not an upcoming appointment", appointmentId);
            return null;
        }

        if (string.IsNullOrWhiteSpace(appointment.Patient.Email))
        {
            logger.LogInformation("No email for appointment {AppointmentId}: the patient has no email address", appointmentId);
            return null;
        }

        return appointment;
    }

    private static string BuildBody(Appointment appointment, string intro) => $"""
        <p>Dear {WebUtility.HtmlEncode(appointment.Patient.FullName)},</p>
        <p>{intro}</p>
        <ul>
            <li>Doctor: {WebUtility.HtmlEncode(appointment.Doctor.FullName)}</li>
            <li>Clinic: {WebUtility.HtmlEncode(appointment.Doctor.Clinic.Name)}</li>
            <li>Location: {WebUtility.HtmlEncode(appointment.Doctor.Clinic.Location)}</li>
            <li>Time: {appointment.StartTime:yyyy-MM-dd HH:mm} - {appointment.EndTime:HH:mm}</li>
        </ul>
        """;
}
