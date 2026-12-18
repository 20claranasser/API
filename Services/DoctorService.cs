using ClinicManagement.Api.DTOs;
using ClinicManagement.Api.Entities;
using ClinicManagement.Api.Exceptions;
using ClinicManagement.Api.Mappings;
using ClinicManagement.Api.Repositories;

namespace ClinicManagement.Api.Services;

public class DoctorService : IDoctorService
{
    private readonly IGenericRepository<Doctor> _doctors;
    private readonly IGenericRepository<Clinic> _clinics;

    public DoctorService(IGenericRepository<Doctor> doctors, IGenericRepository<Clinic> clinics)
    {
        _doctors = doctors;
        _clinics = clinics;
    }

    public async Task<IEnumerable<DoctorDto>> GetAllAsync(CancellationToken ct)
    {
        var doctors = await _doctors.GetAllAsync(ct, d => d.Clinic);
        return doctors.Select(d => d.ToDto());
    }

    public async Task<DoctorDto?> GetByIdAsync(int id, CancellationToken ct)
    {
        var doctor = await _doctors.GetByIdAsync(id, ct, d => d.Clinic);
        return doctor?.ToDto();
    }

    public async Task<DoctorDto> CreateAsync(CreateDoctorDto dto, CancellationToken ct)
    {
        // clinicId 99 → 400: the body is readable, but it points to nothing.
        var clinic = await _clinics.GetByIdAsync(dto.ClinicId, ct)
            ?? throw new BadRequestException($"Clinic {dto.ClinicId} doesn't exist.");

        var doctor = dto.ToEntity();
        doctor.Clinic = clinic;                 // so the response can show ClinicName

        await _doctors.AddAsync(doctor, ct);
        await _doctors.SaveChangesAsync(ct);
        return doctor.ToDto();
    }

    public async Task<bool> UpdateAsync(int id, UpdateDoctorDto dto, CancellationToken ct)
    {
        var doctor = await _doctors.GetByIdAsync(id, ct);
        if (doctor is null) return false;       // the doctor in the URL → 404

        if (!await _clinics.AnyAsync(c => c.Id == dto.ClinicId, ct))
            throw new BadRequestException($"Clinic {dto.ClinicId} doesn't exist.");   // the body → 400

        doctor.UpdateFrom(dto);
        await _doctors.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct)
    {
        var doctor = await _doctors.GetByIdAsync(id, ct);
        if (doctor is null) return false;

        _doctors.Delete(doctor);
        await _doctors.SaveChangesAsync(ct);
        return true;
    }
}
