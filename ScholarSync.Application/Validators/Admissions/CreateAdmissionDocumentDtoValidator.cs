using FluentValidation;
using ScholarSync.Application.DTOs.Admissions;

namespace ScholarSync.Application.Validators.Admissions;

public class CreateAdmissionDocumentDtoValidator : AbstractValidator<CreateAdmissionDocumentDto>
{
    public CreateAdmissionDocumentDtoValidator()
    {
        RuleFor(x => x.AdmissionApplicationId)
            .GreaterThan(0).WithMessage("A valid admission application ID is required.");

        RuleFor(x => x.DocumentName)
            .NotEmpty().WithMessage("Document name is required.")
            .MaximumLength(200).WithMessage("Document name must not exceed 200 characters.");

        RuleFor(x => x.DocumentUrl)
            .NotEmpty().WithMessage("Document URL is required.")
            .MaximumLength(2000).WithMessage("Document URL must not exceed 2000 characters.")
            .Must(url => Uri.TryCreate(url, UriKind.Absolute, out _))
                .WithMessage("Document URL must be a valid absolute URL.");
    }
}
