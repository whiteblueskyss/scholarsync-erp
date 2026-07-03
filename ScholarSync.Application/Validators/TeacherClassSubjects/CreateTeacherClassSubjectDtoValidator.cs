using FluentValidation;
using ScholarSync.Application.DTOs.TeacherClassSubjects;

namespace ScholarSync.Application.Validators.TeacherClassSubjects;

public class CreateTeacherClassSubjectDtoValidator : AbstractValidator<CreateTeacherClassSubjectDto>
{
    public CreateTeacherClassSubjectDtoValidator()
    {
        RuleFor(x => x.TeacherId)
            .GreaterThan(0).WithMessage("TeacherId must be a valid identifier.");

        RuleFor(x => x.ClassSectionId)
            .GreaterThan(0).WithMessage("ClassSectionId must be a valid identifier.");

        RuleFor(x => x.SubjectId)
            .GreaterThan(0).WithMessage("SubjectId must be a valid identifier.");

        RuleFor(x => x.AcademicYearId)
            .GreaterThan(0).WithMessage("AcademicYearId must be a valid identifier.");
    }
}
