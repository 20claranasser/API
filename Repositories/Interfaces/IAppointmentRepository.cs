using ClinicManagementSystem.Entities;
using ClinicManagementSystem.Repositories.Classes;

namespace ClinicManagementSystem.Repositories.Interfaces;

public interface IAppointmentRepository : IGenericRepository<Appointment, int>
{
    Task<IEnumerable<Appointment>> SearchAsync(int? doctorId, DateOnly? date, CancellationToken ct = default);
    Task<Appointment?> GetByIdWithDetailsAsync(int id, CancellationToken ct = default);
    Task<bool> HasDoctorOverlapAsync(int doctorId, DateTime start, DateTime end, CancellationToken ct = default);
    Task<bool> HasPatientOverlapAsync(int patientId, DateTime start, DateTime end, CancellationToken ct = default);
    Task<IEnumerable<Appointment>> GetByPatientIdAsync(int patientId, CancellationToken ct = default);
    Task<int> CountMissedAsync(DateTime now, CancellationToken ct = default);
    Task<int> MarkNoShowsAsync(DateTime now, CancellationToken ct = default);
    Task<List<int>> GetIdsWithoutReminderAsync(DateOnly date, CancellationToken ct = default);
    Task<int> MarkReminderSentAsync(int id, DateTime sentAt, CancellationToken ct = default);

}
