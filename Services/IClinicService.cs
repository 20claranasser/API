using ClinicManagement.Api.DTOs;

namespace ClinicManagement.Api.Services;

// Unknown id → null or false → the controller returns 404.
public interface IClinicService
{
    Task<IEnumerable<ClinicDto>> GetAllAsync();
    Task<ClinicDto?> GetByIdAsync(int id);
    Task<ClinicDto> CreateAsync(CreateClinicDto dto);
    Task<bool> UpdateAsync(int id, UpdateClinicDto dto);
    Task<bool> SetStatusAsync(int id, bool isActive);
    Task<bool> DeleteAsync(int id);
}
