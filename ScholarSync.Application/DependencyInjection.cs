using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using ScholarSync.Application.Abstractions.Services;
using ScholarSync.Application.Services;

namespace ScholarSync.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // FluentValidation — auto-register all validators in this assembly
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        // Auth
        services.AddScoped<IAuthService, AuthService>();

        // Academic
        services.AddScoped<IAcademicYearService, AcademicYearService>();
        services.AddScoped<ISchoolClassService, SchoolClassService>();
        services.AddScoped<IClassSectionService, ClassSectionService>();
        services.AddScoped<ISubjectService, SubjectService>();
        services.AddScoped<IClassSubjectService, ClassSubjectService>();

        // People
        services.AddScoped<IStudentService, StudentService>();
        services.AddScoped<ITeacherService, TeacherService>();
        services.AddScoped<IStaffService, StaffService>();

        // Enrollments & Assignments
        services.AddScoped<IStudentEnrollmentService, StudentEnrollmentService>();
        services.AddScoped<IClassTeacherAssignmentService, ClassTeacherAssignmentService>();
        services.AddScoped<ITeacherClassSubjectService, TeacherClassSubjectService>();

        // Exams & Results
        services.AddScoped<IExamTypeService, ExamTypeService>();
        services.AddScoped<IExamService, ExamService>();
        services.AddScoped<IExamScheduleService, ExamScheduleService>();
        services.AddScoped<IStudentResultService, StudentResultService>();
        services.AddScoped<IGradeScaleService, GradeScaleService>();

        // Attendance
        services.AddScoped<IStudentAttendanceService, StudentAttendanceService>();
        services.AddScoped<ITeacherAttendanceService, TeacherAttendanceService>();
        services.AddScoped<IStaffAttendanceService, StaffAttendanceService>();

        // Communication & Content
        services.AddScoped<INoticeService, NoticeService>();
        services.AddScoped<IGalleryCategoryService, GalleryCategoryService>();
        services.AddScoped<IGalleryImageService, GalleryImageService>();

        // Admissions
        services.AddScoped<IAdmissionApplicationService, AdmissionApplicationService>();
        services.AddScoped<IAdmissionDocumentService, AdmissionDocumentService>();

        return services;
    }
}
