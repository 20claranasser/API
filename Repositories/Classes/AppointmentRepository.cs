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
