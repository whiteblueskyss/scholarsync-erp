using FluentValidation;
using ScholarSync.Application.DTOs.Attendance;

namespace ScholarSync.Application.Validators.Attendance;

public class CreateStudentAttendanceDtoValidator : AbstractValidator<CreateStudentAttendanceDto>
{
    public CreateStudentAttendanceDtoValidator()
    {
        RuleFor(x => x.StudentEnrollmentId)
            .GreaterThan(0).WithMessage("Student enrollment ID must be a valid positive number.");

        RuleFor(x => x.ClassSectionId)
            .GreaterThan(0).WithMessage("Class section ID must be a valid positive number.");

        RuleFor(x => x.Date)
            .NotEmpty().WithMessage("Attendance date is required.")
            .Must(d => d <= DateOnly.FromDateTime(DateTime.UtcNow))
                .WithMessage("Attendance date cannot be in the future.");

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Invalid attendance status value.");

        RuleFor(x => x.Remarks)
            .MaximumLength(300).WithMessage("Remarks must not exceed 300 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.Remarks));
    }
}
