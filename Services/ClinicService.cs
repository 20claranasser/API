using ClinicManagement.Api.DTOs;
using ClinicManagement.Api.Entities;
using ClinicManagement.Api.Mappings;
using ClinicManagement.Api.Repositories;

namespace ClinicManagement.Api.Services;

public class ClinicService : IClinicService
{
    private readonly IGenericRepository<Clinic> _repo;

    public ClinicService(IGenericRepository<Clinic> repo) => _repo = repo;

    public async Task<IEnumerable<ClinicDto>> GetAllAsync()
    {
        var clinics = await _repo.GetAllAsync();
        return clinics.Select(c => c.ToDto());
    }

    public async Task<ClinicDto?> GetByIdAsync(int id)
    {
        var clinic = await _repo.GetByIdAsync(id);
        return clinic?.ToDto();
    }

    public async Task<ClinicDto> CreateAsync(CreateClinicDto dto)
    {
        var clinic = dto.ToEntity();
        await _repo.AddAsync(clinic);
        await _repo.SaveChangesAsync();
        return clinic.ToDto();          // Id is filled in by the database
    }

    public async Task<bool> UpdateAsync(int id, UpdateClinicDto dto)
    {
        var clinic = await _repo.GetByIdAsync(id);
        if (clinic is null) return false;

        clinic.UpdateFrom(dto);
        _repo.Update(clinic);
        await _repo.SaveChangesAsync();
        return true;
    }

    // Only changes IsActive — a closed clinic is switched off, not deleted.
    public async Task<bool> SetStatusAsync(int id, bool isActive)
    {
        var clinic = await _repo.GetByIdAsync(id);
        if (clinic is null) return false;

        clinic.IsActive = isActive;
        await _repo.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var clinic = await _repo.GetByIdAsync(id);
        if (clinic is null) return false;

        _repo.Delete(clinic);
        await _repo.SaveChangesAsync();
        return true;
    }
}
