using FluentValidation;
using ScholarSync.Application.DTOs.StudentResults;

namespace ScholarSync.Application.Validators.StudentResults;

public class CreateStudentResultDtoValidator : AbstractValidator<CreateStudentResultDto>
{
    public CreateStudentResultDtoValidator()
    {
        RuleFor(x => x.StudentEnrollmentId)
            .GreaterThan(0).WithMessage("A valid student enrollment is required.");

        RuleFor(x => x.ExamScheduleId)
            .GreaterThan(0).WithMessage("A valid exam schedule is required.");

        RuleFor(x => x.MarksObtained)
            .GreaterThanOrEqualTo(0).WithMessage("Marks obtained cannot be negative.")
            .When(x => x.MarksObtained.HasValue);

        RuleFor(x => x.Remarks)
            .MaximumLength(300).WithMessage("Remarks must not exceed 300 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.Remarks));

        RuleFor(x => x)
            .Must(x => x.IsAbsent || x.MarksObtained.HasValue)
            .WithMessage("Marks obtained must be provided when the student is not absent.")
            .OverridePropertyName("MarksObtained");
    }
}
