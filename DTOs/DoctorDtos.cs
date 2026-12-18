using System.ComponentModel.DataAnnotations;
using ClinicManagement.Api.Entities;

namespace ClinicManagement.Api.DTOs;

// Response — the clinic is flattened to ClinicId + ClinicName; Title goes out as text.
public class DoctorDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public string Title { get; set; } = null!;
    public int YearsOfExperience { get; set; }
    public int ClinicId { get; set; }
    public string ClinicName { get; set; } = null!;
}

public class CreateDoctorDto
{
    [Required, StringLength(100)]
    public string FullName { get; set; } = null!;

    [Required, EmailAddress, StringLength(100)]
    public string Email { get; set; } = null!;

    [Required, StringLength(20)]
    public string Phone { get; set; } = null!;

    // Accepts "Consultant"; nullable + [Required] so a missing title is a 400, not "0".
    [Required, EnumDataType(typeof(DoctorTitle))]
    public DoctorTitle? Title { get; set; }

    [Range(0, 60)]
    public int YearsOfExperience { get; set; }

    [Range(1, int.MaxValue)]
    public int ClinicId { get; set; }
}

public class UpdateDoctorDto
{
    [Required, StringLength(100)]
    public string FullName { get; set; } = null!;

    [Required, EmailAddress, StringLength(100)]
    public string Email { get; set; } = null!;

    [Required, StringLength(20)]
    public string Phone { get; set; } = null!;

    [Required, EnumDataType(typeof(DoctorTitle))]
    public DoctorTitle? Title { get; set; }

    [Range(0, 60)]
    public int YearsOfExperience { get; set; }

    [Range(1, int.MaxValue)]
    public int ClinicId { get; set; }
}
