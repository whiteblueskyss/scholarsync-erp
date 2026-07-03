using FluentValidation;
using ScholarSync.Application.DTOs.StudentResults;

namespace ScholarSync.Application.Validators.StudentResults;

public class UpdateStudentResultDtoValidator : AbstractValidator<UpdateStudentResultDto>
{
    public UpdateStudentResultDtoValidator()
    {
        RuleFor(x => x.MarksObtained)
            .GreaterThanOrEqualTo(0).WithMessage("Marks obtained cannot be negative.")
            .When(x => x.MarksObtained.HasValue);

        RuleFor(x => x.Grade)
            .MaximumLength(5).WithMessage("Grade must not exceed 5 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.Grade));

        RuleFor(x => x.GradePoint)
            .GreaterThanOrEqualTo(0).WithMessage("Grade point cannot be negative.")
            .When(x => x.GradePoint.HasValue);

        RuleFor(x => x.Remarks)
            .MaximumLength(300).WithMessage("Remarks must not exceed 300 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.Remarks));

        RuleFor(x => x)
            .Must(x => x.IsAbsent || x.MarksObtained.HasValue)
            .WithMessage("Marks obtained must be provided when the student is not absent.")
            .OverridePropertyName("MarksObtained");
    }
}
