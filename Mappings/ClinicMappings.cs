using ClinicManagement.Api.DTOs;
using ClinicManagement.Api.Entities;

namespace ClinicManagement.Api.Mappings;

public static class ClinicMappings
{
    public static ClinicDto ToDto(this Clinic c) => new()
    {
        Id = c.Id,
        Name = c.Name,
        Specialty = c.Specialty,
        Location = c.Location,
        Phone = c.Phone,
        IsActive = c.IsActive
    };

    // New clinics start active.
    public static Clinic ToEntity(this CreateClinicDto dto) => new()
    {
        Name = dto.Name,
        Specialty = dto.Specialty,
        Location = dto.Location,
        Phone = dto.Phone,
        IsActive = true
    };

    public static void UpdateFrom(this Clinic c, UpdateClinicDto dto)
    {
        c.Name = dto.Name;
        c.Specialty = dto.Specialty;
        c.Location = dto.Location;
        c.Phone = dto.Phone;
    }
}
