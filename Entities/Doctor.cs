using ClinicManagementSystem.Entities.Enums;

namespace ClinicManagementSystem.Entities;

public class Doctor : BaseEntity<int>
{
    public string FullName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public DoctorTitle Title { get; set; }
    public int YearsOfExperience { get; set; }

    public int ClinicId { get; set; }
    public Clinic Clinic { get; set; } = null!;

    public ICollection<Appointment> Appointments { get; set; }
}
