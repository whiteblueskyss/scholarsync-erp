using FluentValidation;
using ScholarSync.Application.DTOs.Students;
using ScholarSync.Application.Validators.Guardians;

namespace ScholarSync.Application.Validators.Students;

public class CreateStudentDtoValidator : AbstractValidator<CreateStudentDto>
{
    public CreateStudentDtoValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Full name is required.")
            .MaximumLength(150).WithMessage("Full name must not exceed 150 characters.");

        RuleFor(x => x.DateOfBirth)
            .NotEmpty().WithMessage("Date of birth is required.")
            .Must(dob => dob < DateOnly.FromDateTime(DateTime.Today))
                .WithMessage("Date of birth must be in the past.")
            .Must(dob => dob >= DateOnly.FromDateTime(DateTime.Today.AddYears(-30)))
                .WithMessage("Date of birth seems invalid. Student cannot be older than 30 years.");

        RuleFor(x => x.Gender)
            .IsInEnum().WithMessage("Invalid gender value.");

        RuleFor(x => x.BloodGroup)
            .IsInEnum().WithMessage("Invalid blood group value.")
            .When(x => x.BloodGroup.HasValue);

        RuleFor(x => x.Email)
            .EmailAddress().WithMessage("Invalid email address.")
            .MaximumLength(150).WithMessage("Email must not exceed 150 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.Email));

        RuleFor(x => x.PhoneNumber)
            .MaximumLength(20).WithMessage("Phone number must not exceed 20 characters.")
            .Matches(@"^\+?[0-9\s\-()]{7,20}$").WithMessage("Invalid phone number format.")
            .When(x => !string.IsNullOrWhiteSpace(x.PhoneNumber));

        RuleFor(x => x.NationalId)
            .MaximumLength(30).WithMessage("National ID must not exceed 30 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.NationalId));

        RuleFor(x => x.PermanentAddress)
            .MaximumLength(500).WithMessage("Permanent address must not exceed 500 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.PermanentAddress));

        RuleFor(x => x.CurrentAddress)
            .MaximumLength(500).WithMessage("Current address must not exceed 500 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.CurrentAddress));

        RuleFor(x => x.AdmissionDate)
            .NotEmpty().WithMessage("Admission date is required.")
            .Must(d => d <= DateOnly.FromDateTime(DateTime.Today))
                .WithMessage("Admission date cannot be in the future.");

        RuleFor(x => x.Guardians)
            .NotEmpty().WithMessage("At least one guardian is required.");

        RuleFor(x => x.Guardians)
            .Must(g => g.Count(x => x.IsPrimary) == 1)
                .WithMessage("Exactly one guardian must be marked as primary.")
            .When(x => x.Guardians.Count > 0);

        RuleForEach(x => x.Guardians)
            .SetValidator(new CreateGuardianDtoValidator());
    }
}
