using FluentValidation;
using ScholarSync.Application.DTOs.Admissions;

namespace ScholarSync.Application.Validators.Admissions;

public class UpdateAdmissionStatusDtoValidator : AbstractValidator<UpdateAdmissionStatusDto>
{
    public UpdateAdmissionStatusDtoValidator()
    {
        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Invalid admission status value.");

        RuleFor(x => x.ReviewRemarks)
            .MaximumLength(500).WithMessage("Review remarks must not exceed 500 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.ReviewRemarks));
    }
}
