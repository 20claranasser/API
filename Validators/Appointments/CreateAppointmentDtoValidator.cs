using ClinicManagementSystem.DTOs.Appointments;
using FluentValidation;

namespace ClinicManagementSystem.Validators.Appointments;

public class CreateAppointmentDtoValidator : AbstractValidator<CreateAppointmentDto>
{
    private static readonly int[] AllowedDurations = [15, 30, 45, 60];
    public CreateAppointmentDtoValidator()
    {
        RuleFor(A => A.DoctorId).GreaterThan(0);
        RuleFor(A => A.PatientId).GreaterThan(0);
        RuleFor(A => A.StartTime)
            .GreaterThan(_ => DateTime.Now)
            .WithMessage("The Appointment must start in the future.");

        RuleFor(A => A.DurationMinutes)
              .Must(d => AllowedDurations.Contains(d))
              .WithMessage("The durations must be 15, 30, 45, or 60 minutes.");
    }
}
