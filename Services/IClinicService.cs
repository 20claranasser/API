using ClinicManagement.Api.DTOs;

namespace ClinicManagement.Api.Services;

// Unknown id → null or false → the controller returns 404.
// Rule failures → throw an AppException → the global handler returns 400 / 409.
public interface IClinicService
{
    Task<IEnumerable<ClinicDto>> GetAllAsync(CancellationToken ct);
    Task<ClinicDto?> GetByIdAsync(int id, CancellationToken ct);
    Task<ClinicDto> CreateAsync(CreateClinicDto dto, CancellationToken ct);
    Task<bool> UpdateAsync(int id, UpdateClinicDto dto, CancellationToken ct);
    Task<bool> SetStatusAsync(int id, bool isActive, CancellationToken ct);
    Task<bool> DeleteAsync(int id, CancellationToken ct);
}
