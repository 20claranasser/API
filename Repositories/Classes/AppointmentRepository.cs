using ClinicManagementSystem.Contexts;
using ClinicManagementSystem.Entities;
using ClinicManagementSystem.Entities.Enums;
using ClinicManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagementSystem.Repositories.Classes;

public class AppointmentRepository(ClinicDbContext dbContext) : GenericRepository<Appointment, int>(dbContext), IAppointmentRepository
{
    public async Task<Appointment?> GetByIdWithDetailsAsync(int id, CancellationToken ct = default)
    {
        return await dbContext.Appointments
                   .Include(A => A.Patient)
                   .Include(A => A.Doctor)
                      .ThenInclude(D => D.Clinic)
                   .FirstOrDefaultAsync(A => A.Id == id);
    }

    public Task<bool> HasDoctorOverlapAsync(int doctorId, DateTime start, DateTime end, CancellationToken ct = default)
    {
        return dbContext.Appointments.AnyAsync(
            A => A.DoctorId == doctorId
            && A.Status == AppointmentStatus.Scheduled
            && A.StartTime < end
            && A.EndTime > start, ct
            );
    }

    // Two appointments overlap when each one starts before the other ends.
    // Only Scheduled appointments count, so a cancelled one frees the time.
    public Task<bool> HasPatientOverlapAsync(int patientId, DateTime start, DateTime end, CancellationToken ct = default)
    {
        return dbContext.Appointments.AnyAsync(
            A => A.PatientId == patientId
            && A.Status == AppointmentStatus.Scheduled
            && A.StartTime < end
            && A.EndTime > start, ct
            );
    }

    public async Task<IEnumerable<Appointment>> GetByPatientIdAsync(int patientId, CancellationToken ct = default)
    {
        return await dbContext.Appointments
                   .AsNoTracking()
                   .Include(A => A.Patient)
                   .Include(A => A.Doctor)
                      .ThenInclude(D => D.Clinic)
                   .Where(A => A.PatientId == patientId)
                   .OrderByDescending(A => A.StartTime)
                   .ToListAsync(ct);
    }

    public Task<int> CountMissedAsync(DateTime now, CancellationToken ct = default)
    {
        return dbContext.Appointments.CountAsync(A => A.Status == AppointmentStatus.Scheduled && A.EndTime <= now, ct);
    }

    // One SQL UPDATE, no entities are loaded. Returns the number of changed rows.
    public Task<int> MarkNoShowsAsync(DateTime now, CancellationToken ct = default)
    {
        return dbContext.Appointments
                   .Where(A => A.Status == AppointmentStatus.Scheduled && A.EndTime <= now)
                   .ExecuteUpdateAsync(S => S.SetProperty(A => A.Status, AppointmentStatus.NoShow), ct);
    }

    public Task<List<int>> GetIdsWithoutReminderAsync(DateOnly date, CancellationToken ct = default)
    {
        var dayStart = date.ToDateTime(TimeOnly.MinValue);
        var dayEnd = dayStart.AddDays(1);

        return dbContext.Appointments
                   .Where(A => A.Status == AppointmentStatus.Scheduled
                       && A.ReminderSentAt == null
                       && A.Patient.Email != null
                       && A.StartTime >= dayStart
                       && A.StartTime < dayEnd)
                   .Select(A => A.Id)
                   .ToListAsync(ct);
    }

    // Updates only this column, so it can't overwrite a status that changed while the email was being sent
    public Task<int> MarkReminderSentAsync(int id, DateTime sentAt, CancellationToken ct = default)
    {
        return dbContext.Appointments
                   .Where(A => A.Id == id)
                   .ExecuteUpdateAsync(S => S.SetProperty(A => A.ReminderSentAt, sentAt), ct);
    }

    public async Task<IEnumerable<Appointment>> SearchAsync(int? doctorId, DateOnly? date, CancellationToken ct = default)
    {
        var query = dbContext.Appointments.Include(A => A.Patient).Include(A => A.Doctor).ThenInclude(D => D.Clinic).AsNoTracking();

        if (doctorId is not null)
            query = query.Where(A => A.DoctorId == doctorId);

        if (date is not null)
            query = query.Where(a => a.StartTime >= date.Value.ToDateTime(TimeOnly.MinValue) && a.StartTime < date.Value.ToDateTime(TimeOnly.MinValue).AddDays(1));

        return await query.OrderBy(A => A.StartTime).ToListAsync(ct);

    }
}
