using ClinicManagementSystem.DTOs.Patients;
using FluentValidation;

namespace ClinicManagementSystem.Validators.Patients;

public class CreatePatientDtoValidator : AbstractValidator<CreatePatientDto>
{
    public CreatePatientDtoValidator()
    {
        RuleFor(P => P.FullName).NotEmpty().Length(3, 100);
        RuleFor(P => P.Phone)
            .NotEmpty()
            .Matches(@"^01[0125]\d{8}$")
            .WithMessage("Enter a valid egyptian mobile number");

        RuleFor(P => P.Email)
               .EmailAddress()
               .MaximumLength(100)
               .When(P => !string.IsNullOrWhiteSpace(P.Email));

        RuleFor(P => P.DateOfBirth).LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.Today))
              .WithMessage("Date Of Birth can't be in the future");

        RuleFor(P => P.Gender).IsInEnum();
    }
}
