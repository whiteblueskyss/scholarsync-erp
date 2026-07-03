using FluentValidation;
using ScholarSync.Application.DTOs.ExamSchedules;

namespace ScholarSync.Application.Validators.ExamSchedules;

public class CreateExamScheduleDtoValidator : AbstractValidator<CreateExamScheduleDto>
{
    public CreateExamScheduleDtoValidator()
    {
        RuleFor(x => x.ExamId)
            .GreaterThan(0).WithMessage("A valid exam is required.");

        RuleFor(x => x.ClassSectionId)
            .GreaterThan(0).WithMessage("A valid class section is required.");

        RuleFor(x => x.SubjectId)
            .GreaterThan(0).WithMessage("A valid subject is required.");

        RuleFor(x => x.ExamDate)
            .NotEmpty().WithMessage("Exam date is required.");

        RuleFor(x => x.StartTime)
            .NotEmpty().WithMessage("Start time is required.");

        RuleFor(x => x.EndTime)
            .NotEmpty().WithMessage("End time is required.")
            .GreaterThan(x => x.StartTime).WithMessage("End time must be after start time.");

        RuleFor(x => x.TotalMarks)
            .GreaterThan(0).WithMessage("Total marks must be greater than zero.");

        RuleFor(x => x.PassMarks)
            .GreaterThan(0).WithMessage("Pass marks must be greater than zero.")
            .LessThanOrEqualTo(x => x.TotalMarks).WithMessage("Pass marks cannot exceed total marks.");

        RuleFor(x => x.Venue)
            .MaximumLength(100).WithMessage("Venue must not exceed 100 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.Venue));
    }
}
