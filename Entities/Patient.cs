using ClinicManagementSystem.Entities.Enums;

namespace ClinicManagementSystem.Entities;

public class Patient : BaseEntity<int>
{
    public string FullName { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public string? Email { get; set; }
    public DateOnly DateOfBirth { get; set; }
    public Gender Gender { get; set; }

    public ICollection<Appointment> Appointments { get; set; }

}
