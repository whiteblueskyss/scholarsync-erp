using FluentValidation;
using ScholarSync.Application.DTOs.Guardians;

namespace ScholarSync.Application.Validators.Guardians;

public class CreateGuardianDtoValidator : AbstractValidator<CreateGuardianDto>
{
    public CreateGuardianDtoValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Guardian name is required.")
            .MaximumLength(150).WithMessage("Guardian name must not exceed 150 characters.");

        RuleFor(x => x.Relationship)
            .IsInEnum().WithMessage("Invalid guardian relationship.");

        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("Guardian phone number is required.")
            .MaximumLength(20).WithMessage("Phone number must not exceed 20 characters.")
            .Matches(@"^\+?[0-9\s\-()]{7,20}$").WithMessage("Invalid phone number format.");

        RuleFor(x => x.Email)
            .EmailAddress().WithMessage("Invalid email address.")
            .MaximumLength(150).WithMessage("Email must not exceed 150 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.Email));

        RuleFor(x => x.Occupation)
            .MaximumLength(100).WithMessage("Occupation must not exceed 100 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.Occupation));
    }
}
