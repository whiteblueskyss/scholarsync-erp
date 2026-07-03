using FluentValidation;
using ScholarSync.Application.DTOs.Admissions;

namespace ScholarSync.Application.Validators.Admissions;

public class CreateAdmissionApplicationDtoValidator : AbstractValidator<CreateAdmissionApplicationDto>
{
    public CreateAdmissionApplicationDtoValidator()
    {
        RuleFor(x => x.ApplicantName)
            .NotEmpty().WithMessage("Applicant name is required.")
            .MaximumLength(150).WithMessage("Applicant name must not exceed 150 characters.");

        RuleFor(x => x.DateOfBirth)
            .NotEmpty().WithMessage("Date of birth is required.")
            .Must(dob => dob < DateOnly.FromDateTime(DateTime.Today))
                .WithMessage("Date of birth must be in the past.")
            .Must(dob => dob >= DateOnly.FromDateTime(DateTime.Today.AddYears(-25)))
                .WithMessage("Date of birth is invalid. Applicant cannot be older than 25 years.");

        RuleFor(x => x.Gender)
            .IsInEnum().WithMessage("Invalid gender value.");

        RuleFor(x => x.FatherName)
            .NotEmpty().WithMessage("Father's name is required.")
            .MaximumLength(150).WithMessage("Father's name must not exceed 150 characters.");

        RuleFor(x => x.MotherName)
            .NotEmpty().WithMessage("Mother's name is required.")
            .MaximumLength(150).WithMessage("Mother's name must not exceed 150 characters.");

        RuleFor(x => x.GuardianPhone)
            .NotEmpty().WithMessage("Guardian phone is required.")
            .MaximumLength(20).WithMessage("Guardian phone must not exceed 20 characters.")
            .Matches(@"^\+?[0-9\s\-()]{7,20}$").WithMessage("Invalid guardian phone number format.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Invalid email address.")
            .MaximumLength(150).WithMessage("Email must not exceed 150 characters.");

        RuleFor(x => x.PresentAddress)
            .NotEmpty().WithMessage("Present address is required.")
            .MaximumLength(500).WithMessage("Present address must not exceed 500 characters.");

        RuleFor(x => x.PermanentAddress)
            .NotEmpty().WithMessage("Permanent address is required.")
            .MaximumLength(500).WithMessage("Permanent address must not exceed 500 characters.");

        RuleFor(x => x.AppliedClass)
            .IsInEnum().WithMessage("Invalid class value.");

        RuleFor(x => x.PreviousSchool)
            .MaximumLength(200).WithMessage("Previous school name must not exceed 200 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.PreviousSchool));

        RuleFor(x => x.PreviousGPA)
            .InclusiveBetween(0m, 5m).WithMessage("Previous GPA must be between 0.00 and 5.00.")
            .When(x => x.PreviousGPA.HasValue);
    }
}
