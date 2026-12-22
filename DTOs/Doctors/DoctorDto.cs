namespace ClinicManagementSystem.DTOs.Doctors;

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
