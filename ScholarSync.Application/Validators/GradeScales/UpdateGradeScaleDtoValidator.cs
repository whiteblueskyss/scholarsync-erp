using FluentValidation;
using ScholarSync.Application.DTOs.GradeScales;

namespace ScholarSync.Application.Validators.GradeScales;

public class UpdateGradeScaleDtoValidator : AbstractValidator<UpdateGradeScaleDto>
{
    public UpdateGradeScaleDtoValidator()
    {
        RuleFor(x => x.AcademicYearId)
            .GreaterThan(0).WithMessage("Academic year ID must be a positive number.")
            .When(x => x.AcademicYearId.HasValue);

        RuleFor(x => x.GradeLetter)
            .NotEmpty().WithMessage("Grade letter is required.")
            .MaximumLength(5).WithMessage("Grade letter must not exceed 5 characters.");

        RuleFor(x => x.MinPercentage)
            .InclusiveBetween(0m, 100m).WithMessage("Minimum percentage must be between 0 and 100.");

        RuleFor(x => x.MaxPercentage)
            .InclusiveBetween(0m, 100m).WithMessage("Maximum percentage must be between 0 and 100.")
            .GreaterThan(x => x.MinPercentage).WithMessage("Maximum percentage must be greater than minimum percentage.");

        RuleFor(x => x.GradePoint)
            .GreaterThanOrEqualTo(0).WithMessage("Grade point cannot be negative.");

        RuleFor(x => x.Description)
            .MaximumLength(100).WithMessage("Description must not exceed 100 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.Description));
    }
}
