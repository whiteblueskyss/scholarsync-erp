using FluentValidation;
using ScholarSync.Application.DTOs.Enrollments;

namespace ScholarSync.Application.Validators.Enrollments;

public class UpdateEnrollmentDtoValidator : AbstractValidator<UpdateEnrollmentDto>
{
    public UpdateEnrollmentDtoValidator()
    {
        RuleFor(x => x.RollNumber)
            .NotEmpty().WithMessage("Roll number is required.")
            .MaximumLength(20).WithMessage("Roll number must not exceed 20 characters.");
    }
}
