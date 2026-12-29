using ClinicManagementSystem.Entities.Enums;

namespace ClinicManagementSystem.Entities;

public class Appointment : BaseEntity<int>
{
    public int DoctorId { get; set; }
    public Doctor Doctor { get; set; }
    public int PatientId { get; set; }
    public Patient Patient { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public AppointmentStatus Status { get; set; } = AppointmentStatus.Scheduled;
    public DateTime? ReminderSentAt { get; set; } // null = the reminder email is not sent yet
}
