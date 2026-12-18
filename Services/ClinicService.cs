using ClinicManagement.Api.DTOs;
using ClinicManagement.Api.Entities;
using ClinicManagement.Api.Exceptions;
using ClinicManagement.Api.Mappings;
using ClinicManagement.Api.Repositories;

namespace ClinicManagement.Api.Services;

public class ClinicService : IClinicService
{
    private readonly IGenericRepository<Clinic> _clinics;
    private readonly IGenericRepository<Doctor> _doctors;

    public ClinicService(IGenericRepository<Clinic> clinics, IGenericRepository<Doctor> doctors)
    {
        _clinics = clinics;
        _doctors = doctors;
    }

    public async Task<IEnumerable<ClinicDto>> GetAllAsync(CancellationToken ct)
    {
        var clinics = await _clinics.GetAllAsync(ct);
        return clinics.Select(c => c.ToDto());
    }

    public async Task<ClinicDto?> GetByIdAsync(int id, CancellationToken ct)
    {
        var clinic = await _clinics.GetByIdAsync(id, ct);
        return clinic?.ToDto();
    }

    public async Task<ClinicDto> CreateAsync(CreateClinicDto dto, CancellationToken ct)
    {
        // Create: the name must not exist already → 409
        if (await _clinics.AnyAsync(c => c.Name == dto.Name, ct))
            throw new ConflictException($"A clinic named '{dto.Name}' already exists.");

        var clinic = dto.ToEntity();
        await _clinics.AddAsync(clinic, ct);
        await _clinics.SaveChangesAsync(ct);
        return clinic.ToDto();
    }

    public async Task<bool> UpdateAsync(int id, UpdateClinicDto dto, CancellationToken ct)
    {
        var clinic = await _clinics.GetByIdAsync(id, ct);
        if (clinic is null) return false;

        // Update: the name must not belong to ANOTHER clinic → 409
        if (await _clinics.AnyAsync(c => c.Name == dto.Name && c.Id != id, ct))
            throw new ConflictException($"Another clinic is already named '{dto.Name}'.");

        clinic.UpdateFrom(dto);
        await _clinics.SaveChangesAsync(ct);
        return true;
    }

    // Only changes IsActive — a closed clinic is switched off, not deleted.
    public async Task<bool> SetStatusAsync(int id, bool isActive, CancellationToken ct)
    {
        var clinic = await _clinics.GetByIdAsync(id, ct);
        if (clinic is null) return false;

        clinic.IsActive = isActive;
        await _clinics.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct)
    {
        var clinic = await _clinics.GetByIdAsync(id, ct);
        if (clinic is null) return false;

        // Doctors still work here → 409 (switch it off with PATCH /status instead)
        if (await _doctors.AnyAsync(d => d.ClinicId == id, ct))
            throw new ConflictException(
                $"Clinic '{clinic.Name}' still has doctors. Move them or deactivate the clinic instead.");

        _clinics.Delete(clinic);
        await _clinics.SaveChangesAsync(ct);
        return true;
    }
}
