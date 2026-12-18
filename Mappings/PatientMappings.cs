using ClinicManagement.Api.DTOs;
using ClinicManagement.Api.Entities;

namespace ClinicManagement.Api.Mappings;

public static class PatientMappings
{
    // The enum is mapped to text here: Gender.Female → "Female".
    public static PatientDto ToDto(this Patient p) => new()
    {
        Id = p.Id,
        FullName = p.FullName,
        Phone = p.Phone,
        Email = p.Email,
        DateOfBirth = p.DateOfBirth,
        Gender = p.Gender.ToString()
    };

    public static Patient ToEntity(this CreatePatientDto dto) => new()
    {
        FullName = dto.FullName,
        Phone = dto.Phone,
        Email = dto.Email,
        DateOfBirth = dto.DateOfBirth!.Value,
        Gender = dto.Gender!.Value
    };

    public static void UpdateFrom(this Patient p, UpdatePatientDto dto)
    {
        p.FullName = dto.FullName;
        p.Phone = dto.Phone;
        p.Email = dto.Email;
        p.DateOfBirth = dto.DateOfBirth!.Value;
        p.Gender = dto.Gender!.Value;
    }
}
