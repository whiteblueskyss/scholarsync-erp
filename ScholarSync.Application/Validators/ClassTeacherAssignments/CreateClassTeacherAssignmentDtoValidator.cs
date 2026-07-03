using FluentValidation;
using ScholarSync.Application.DTOs.ClassTeacherAssignments;

namespace ScholarSync.Application.Validators.ClassTeacherAssignments;

public class CreateClassTeacherAssignmentDtoValidator : AbstractValidator<CreateClassTeacherAssignmentDto>
{
    public CreateClassTeacherAssignmentDtoValidator()
    {
        RuleFor(x => x.TeacherId)
            .GreaterThan(0).WithMessage("TeacherId must be a valid identifier.");

        RuleFor(x => x.ClassSectionId)
            .GreaterThan(0).WithMessage("ClassSectionId must be a valid identifier.");

        RuleFor(x => x.AcademicYearId)
            .GreaterThan(0).WithMessage("AcademicYearId must be a valid identifier.");

        RuleFor(x => x.AssignedDate)
            .NotEmpty().WithMessage("Assigned date is required.")
            .Must(d => d <= DateOnly.FromDateTime(DateTime.Today))
                .WithMessage("Assigned date cannot be in the future.");
    }
}
