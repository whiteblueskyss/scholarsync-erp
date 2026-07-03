using FluentValidation;
using ScholarSync.Application.DTOs.Enrollments;

namespace ScholarSync.Application.Validators.Enrollments;

public class CreateEnrollmentDtoValidator : AbstractValidator<CreateEnrollmentDto>
{
    public CreateEnrollmentDtoValidator()
    {
        RuleFor(x => x.StudentId)
            .GreaterThan(0).WithMessage("StudentId must be a valid identifier.");

        RuleFor(x => x.ClassSectionId)
            .GreaterThan(0).WithMessage("ClassSectionId must be a valid identifier.");

        RuleFor(x => x.AcademicYearId)
            .GreaterThan(0).WithMessage("AcademicYearId must be a valid identifier.");

        RuleFor(x => x.RollNumber)
            .NotEmpty().WithMessage("Roll number is required.")
            .MaximumLength(20).WithMessage("Roll number must not exceed 20 characters.");

        RuleFor(x => x.EnrollmentDate)
            .NotEmpty().WithMessage("Enrollment date is required.")
            .Must(d => d <= DateOnly.FromDateTime(DateTime.Today))
                .WithMessage("Enrollment date cannot be in the future.");
    }
}
