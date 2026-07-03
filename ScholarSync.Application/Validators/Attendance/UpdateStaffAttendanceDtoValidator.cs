using FluentValidation;
using ScholarSync.Application.DTOs.Attendance;

namespace ScholarSync.Application.Validators.Attendance;

public class UpdateStaffAttendanceDtoValidator : AbstractValidator<UpdateStaffAttendanceDto>
{
    public UpdateStaffAttendanceDtoValidator()
    {
        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Invalid attendance status value.");

        RuleFor(x => x.Remarks)
            .MaximumLength(300).WithMessage("Remarks must not exceed 300 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.Remarks));
    }
}
