using FluentValidation;
using ScholarSync.Application.DTOs.ExamTypes;

namespace ScholarSync.Application.Validators.ExamTypes;

public class UpdateExamTypeDtoValidator : AbstractValidator<UpdateExamTypeDto>
{
    public UpdateExamTypeDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Exam type name is required.")
            .MaximumLength(100).WithMessage("Exam type name must not exceed 100 characters.");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Description must not exceed 500 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.Description));

        RuleFor(x => x.TotalMarksWeightage)
            .InclusiveBetween(0m, 100m).WithMessage("Total marks weightage must be between 0 and 100.")
            .When(x => x.TotalMarksWeightage.HasValue);
    }
}
