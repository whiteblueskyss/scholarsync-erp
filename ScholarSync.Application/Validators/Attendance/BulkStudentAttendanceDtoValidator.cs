using FluentValidation;
using ScholarSync.Application.DTOs.Attendance;

namespace ScholarSync.Application.Validators.Attendance;

public class BulkStudentAttendanceDtoValidator : AbstractValidator<BulkStudentAttendanceDto>
{
    public BulkStudentAttendanceDtoValidator()
    {
        RuleFor(x => x.ClassSectionId)
            .GreaterThan(0).WithMessage("Class section ID must be a valid positive number.");

        RuleFor(x => x.Date)
            .NotEmpty().WithMessage("Attendance date is required.")
            .Must(d => d <= DateOnly.FromDateTime(DateTime.UtcNow))
                .WithMessage("Attendance date cannot be in the future.");

        RuleFor(x => x.Items)
            .NotEmpty().WithMessage("At least one attendance item is required.")
            .Must(items => items.Count <= 500).WithMessage("Bulk operation cannot exceed 500 items at once.");

        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.StudentEnrollmentId)
                .GreaterThan(0).WithMessage("Student enrollment ID must be a valid positive number.");

            item.RuleFor(i => i.Status)
                .IsInEnum().WithMessage("Invalid attendance status value.");

            item.RuleFor(i => i.Remarks)
                .MaximumLength(300).WithMessage("Remarks must not exceed 300 characters.")
                .When(i => !string.IsNullOrWhiteSpace(i.Remarks));
        });
    }
}
