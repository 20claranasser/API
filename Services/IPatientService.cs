using ClinicManagement.Api.DTOs;

namespace ClinicManagement.Api.Services;

// The service speaks DTOs. Every method also receives a CancellationToken and passes it down.
public interface IPatientService
{
    Task<IEnumerable<PatientDto>> GetAllAsync(CancellationToken ct);
    Task<PatientDto?> GetByIdAsync(int id, CancellationToken ct);
    Task<PatientDto> CreateAsync(CreatePatientDto dto, CancellationToken ct);
    Task<bool> UpdateAsync(int id, UpdatePatientDto dto, CancellationToken ct);
    Task<bool> DeleteAsync(int id, CancellationToken ct);
}
