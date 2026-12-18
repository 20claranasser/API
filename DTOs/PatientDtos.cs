using System.ComponentModel.DataAnnotations;
using ClinicManagement.Api.Entities;

namespace ClinicManagement.Api.DTOs;

// Response — Gender goes out as text: "Female", not 2.
public class PatientDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public string? Email { get; set; }
    public DateOnly DateOfBirth { get; set; }
    public string Gender { get; set; } = null!;
}

// No Id, no CreatedAt → no overposting.
public class CreatePatientDto
{
    [Required, StringLength(100)]
    public string FullName { get; set; } = null!;

    [Required, StringLength(20)]
    public string Phone { get; set; } = null!;

    [EmailAddress, StringLength(100)]
    public string? Email { get; set; }

    [Required]                                   // "1999-05-18"
    public DateOnly? DateOfBirth { get; set; }

    [Required, EnumDataType(typeof(Gender))]     // "Male" / "Female"
    public Gender? Gender { get; set; }
}

// The Id comes from the route.
public class UpdatePatientDto
{
    [Required, StringLength(100)]
    public string FullName { get; set; } = null!;

    [Required, StringLength(20)]
    public string Phone { get; set; } = null!;

    [EmailAddress, StringLength(100)]
    public string? Email { get; set; }

    [Required]
    public DateOnly? DateOfBirth { get; set; }

    [Required, EnumDataType(typeof(Gender))]
    public Gender? Gender { get; set; }
}
