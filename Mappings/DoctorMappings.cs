using ClinicManagement.Api.DTOs;
using ClinicManagement.Api.Entities;

namespace ClinicManagement.Api.Mappings;

public static class DoctorMappings
{
    // Needs doctor.Clinic loaded (Include) for ClinicName.
    public static DoctorDto ToDto(this Doctor d) => new()
    {
        Id = d.Id,
        FullName = d.FullName,
        Email = d.Email,
        Phone = d.Phone,
        Title = d.Title.ToString(),
        YearsOfExperience = d.YearsOfExperience,
        ClinicId = d.ClinicId,
        ClinicName = d.Clinic?.Name ?? string.Empty
    };

    public static Doctor ToEntity(this CreateDoctorDto dto) => new()
    {
        FullName = dto.FullName,
        Email = dto.Email,
        Phone = dto.Phone,
        Title = dto.Title!.Value,
        YearsOfExperience = dto.YearsOfExperience,
        ClinicId = dto.ClinicId
    };

    public static void UpdateFrom(this Doctor d, UpdateDoctorDto dto)
    {
        d.FullName = dto.FullName;
        d.Email = dto.Email;
        d.Phone = dto.Phone;
        d.Title = dto.Title!.Value;
        d.YearsOfExperience = dto.YearsOfExperience;
        d.ClinicId = dto.ClinicId;
    }
}
