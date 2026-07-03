using FluentValidation;
using ScholarSync.Application.DTOs.Exams;

namespace ScholarSync.Application.Validators.Exams;

public class CreateExamDtoValidator : AbstractValidator<CreateExamDto>
{
    public CreateExamDtoValidator()
    {
        RuleFor(x => x.ExamTypeId)
            .GreaterThan(0).WithMessage("A valid exam type is required.");

        RuleFor(x => x.AcademicYearId)
            .GreaterThan(0).WithMessage("A valid academic year is required.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Exam name is required.")
            .MaximumLength(150).WithMessage("Exam name must not exceed 150 characters.");

        RuleFor(x => x.StartDate)
            .NotEmpty().WithMessage("Start date is required.");

        RuleFor(x => x.EndDate)
            .NotEmpty().WithMessage("End date is required.")
            .GreaterThanOrEqualTo(x => x.StartDate).WithMessage("End date must be on or after the start date.");
    }
}
