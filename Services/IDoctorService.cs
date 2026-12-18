using ClinicManagement.Api.DTOs;

namespace ClinicManagement.Api.Services;

public interface IDoctorService
{
    Task<IEnumerable<DoctorDto>> GetAllAsync(CancellationToken ct);
    Task<DoctorDto?> GetByIdAsync(int id, CancellationToken ct);
    Task<DoctorDto> CreateAsync(CreateDoctorDto dto, CancellationToken ct);
    Task<bool> UpdateAsync(int id, UpdateDoctorDto dto, CancellationToken ct);
    Task<bool> DeleteAsync(int id, CancellationToken ct);
}
