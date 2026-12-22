using ClinicManagementSystem.Entities.Enums;

namespace ClinicManagementSystem.DTOs.Patients;

public class PatientDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public string? Email { get; set; }
    public DateOnly DateOfBirth { get; set; }
    public string Gender { get; set; }
}
