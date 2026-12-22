using ClinicManagementSystem.Entities.Enums;

namespace ClinicManagementSystem.DTOs.Patients;

public class UpdatePatientDto
{
    public string FullName { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public string? Email { get; set; }
    public DateOnly DateOfBirth { get; set; }
    public Gender Gender { get; set; }
}
