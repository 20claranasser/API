using ClinicManagement.Api.DTOs;
using ClinicManagement.Api.Entities;
using ClinicManagement.Api.Exceptions;
using ClinicManagement.Api.Mappings;
using ClinicManagement.Api.Repositories;

namespace ClinicManagement.Api.Services;

public class PatientService : IPatientService
{
    private readonly IGenericRepository<Patient> _patients;

    public PatientService(IGenericRepository<Patient> patients) => _patients = patients;

    public async Task<IEnumerable<PatientDto>> GetAllAsync(CancellationToken ct)
    {
        var patients = await _patients.GetAllAsync(ct);
        return patients.Select(p => p.ToDto());     // an empty list is still 200
    }

    public async Task<PatientDto?> GetByIdAsync(int id, CancellationToken ct)
    {
        var patient = await _patients.GetByIdAsync(id, ct);
        return patient?.ToDto();
    }

    public async Task<PatientDto> CreateAsync(CreatePatientDto dto, CancellationToken ct)
    {
        EnsureBirthDateIsValid(dto.DateOfBirth!.Value);

        // Rule SC-3: two patients can't share a phone → friendly 409 before the unique index fails
        if (await _patients.AnyAsync(p => p.Phone == dto.Phone, ct))
            throw new ConflictException($"A patient with phone '{dto.Phone}' is already registered.");

        var patient = dto.ToEntity();
        await _patients.AddAsync(patient, ct);
        await _patients.SaveChangesAsync(ct);
        return patient.ToDto();
    }

    public async Task<bool> UpdateAsync(int id, UpdatePatientDto dto, CancellationToken ct)
    {
        var patient = await _patients.GetByIdAsync(id, ct);
        if (patient is null) return false;

        EnsureBirthDateIsValid(dto.DateOfBirth!.Value);

        if (await _patients.AnyAsync(p => p.Phone == dto.Phone && p.Id != id, ct))
            throw new ConflictException($"Another patient already uses phone '{dto.Phone}'.");

        patient.UpdateFrom(dto);
        await _patients.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct)
    {
        var patient = await _patients.GetByIdAsync(id, ct);
        if (patient is null) return false;

        _patients.Delete(patient);
        await _patients.SaveChangesAsync(ct);
        return true;
    }

    private static void EnsureBirthDateIsValid(DateOnly dateOfBirth)
    {
        if (dateOfBirth > DateOnly.FromDateTime(DateTime.UtcNow))
            throw new BadRequestException("Date of birth can't be in the future.");
    }
}
