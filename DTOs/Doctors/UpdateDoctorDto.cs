using ClinicManagementSystem.Entities.Enums;

namespace ClinicManagementSystem.DTOs.Doctors;

public class UpdateDoctorDto
{
    public string FullName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public DoctorTitle Title { get; set; }
    public int YearsOfExperience { get; set; }
    public int ClinicId { get; set; }
}
