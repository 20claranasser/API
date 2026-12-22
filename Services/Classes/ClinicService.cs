using AutoMapper;
using ClinicManagementSystem.DTOs.Clinics;
using ClinicManagementSystem.Entities;
using ClinicManagementSystem.Exceptions;
using ClinicManagementSystem.Repositories.Interfaces;
using ClinicManagementSystem.Services.Interfaces;

namespace ClinicManagementSystem.Services.Classes;

public class ClinicService(
    IGenericRepository<Clinic, int> clinicRepository,
    IMapper mapper
    ) : IClinicService
{

    public async Task<IEnumerable<ClinicDto>> GetAllAsync(CancellationToken ct = default)
    {
        var clinics = await clinicRepository.GetAllAsync(ct);
        return mapper.Map<IEnumerable<ClinicDto>>(clinics);
    }
    public async Task<ClinicDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var clinic = await clinicRepository.GetByIdAsync(id, ct);
        return mapper.Map<ClinicDto>(clinic);
    }
    public async Task<ClinicDto> CreateAsync(CreateClinicDto dto, CancellationToken ct = default)
    {
        if (await clinicRepository.AnyAsync(C => C.Name == dto.Name))
            throw new ConflictException($"Clinic With name: {dto.Name} is already exists");

        var clinic = mapper.Map<Clinic>(dto);
        await clinicRepository.AddAsync(clinic);
        return mapper.Map<ClinicDto>(clinic);
    }
    public async Task<bool> UpdateAsync(int id, UpdateClinicDto dto, CancellationToken ct = default)
    {
        var clinic = await clinicRepository.GetByIdAsync(id, ct);
        if (clinic is null) return false;

        if (await clinicRepository.AnyAsync(C => C.Name == dto.Name))
            throw new ConflictException($"Clinic With name: {dto.Name} is already exists");

        mapper.Map(dto, clinic);
        return await clinicRepository.UpdateAsync(clinic) > 0;
    }
    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var clinic = await clinicRepository.GetByIdAsync(id, ct);
        if (clinic is null) return false;
        return await clinicRepository.DeleteAsync(clinic, ct) > 0;
    }
    public async Task<bool> ChangeStatusAsync(int id, UpdateClinicStatusDto dto, CancellationToken ct = default)
    {
        var clinic = await clinicRepository.GetByIdAsync(id, ct);
        if (clinic is null) return false;
        clinic.IsActive = dto.IsActive;
        return await clinicRepository.UpdateAsync(clinic) > 0;
    }


}
