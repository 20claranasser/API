using ClinicManagementSystem.DTOs.Appointments;
using ClinicManagementSystem.DTOs.Patients;

namespace ClinicManagementSystem.Services.Interfaces;

public interface IPatientService
{
    Task<IEnumerable<PatientDto>> GetAllAsync(CancellationToken ct = default);
    Task<PatientDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<PatientDto> CreateAsync(CreatePatientDto dto, CancellationToken ct = default);
    Task<bool> UpdateAsync(int id, UpdatePatientDto dto, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
    Task<IEnumerable<AppointmentDto>> GetAppointmentsAsync(int id, CancellationToken ct = default);
}
