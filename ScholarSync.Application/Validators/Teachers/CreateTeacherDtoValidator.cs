using FluentValidation;
using ScholarSync.Application.DTOs.Teachers;

namespace ScholarSync.Application.Validators.Teachers;

public class CreateTeacherDtoValidator : AbstractValidator<CreateTeacherDto>
{
    public CreateTeacherDtoValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Full name is required.")
            .MaximumLength(150).WithMessage("Full name must not exceed 150 characters.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Invalid email address.")
            .MaximumLength(150).WithMessage("Email must not exceed 150 characters.");

        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("Phone number is required.")
            .MaximumLength(20).WithMessage("Phone number must not exceed 20 characters.")
            .Matches(@"^\+?[0-9\s\-()]{7,20}$").WithMessage("Invalid phone number format.");

        RuleFor(x => x.Designation)
            .NotEmpty().WithMessage("Designation is required.")
            .MaximumLength(100).WithMessage("Designation must not exceed 100 characters.");

        RuleFor(x => x.DateOfBirth)
            .NotEmpty().WithMessage("Date of birth is required.")
            .Must(dob => dob < DateOnly.FromDateTime(DateTime.Today))
                .WithMessage("Date of birth must be in the past.")
            .Must(dob => dob >= DateOnly.FromDateTime(DateTime.Today.AddYears(-80)))
                .WithMessage("Date of birth seems invalid.");

        RuleFor(x => x.Gender)
            .IsInEnum().WithMessage("Invalid gender value.");

        RuleFor(x => x.BloodGroup)
            .IsInEnum().WithMessage("Invalid blood group value.");

        RuleFor(x => x.NationalId)
            .NotEmpty().WithMessage("National ID is required.")
            .MaximumLength(30).WithMessage("National ID must not exceed 30 characters.");

        RuleFor(x => x.PresentAddress)
            .NotEmpty().WithMessage("Present address is required.")
            .MaximumLength(500).WithMessage("Present address must not exceed 500 characters.");

        RuleFor(x => x.PermanentAddress)
            .NotEmpty().WithMessage("Permanent address is required.")
            .MaximumLength(500).WithMessage("Permanent address must not exceed 500 characters.");

        RuleFor(x => x.EducationalQualification)
            .NotEmpty().WithMessage("Educational qualification is required.")
            .MaximumLength(200).WithMessage("Educational qualification must not exceed 200 characters.");

        RuleFor(x => x.JoiningDate)
            .NotEmpty().WithMessage("Joining date is required.")
            .Must(d => d <= DateOnly.FromDateTime(DateTime.Today))
                .WithMessage("Joining date cannot be in the future.");

        RuleFor(x => x.EmploymentType)
            .IsInEnum().WithMessage("Invalid employment type.");

        RuleFor(x => x.PhotoUrl)
            .MaximumLength(500).WithMessage("Photo URL must not exceed 500 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.PhotoUrl));

        RuleFor(x => x.EmployeeId)
            .MaximumLength(20).WithMessage("Employee ID must not exceed 20 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.EmployeeId));
    }
}
