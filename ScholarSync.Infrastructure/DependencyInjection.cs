using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ScholarSync.Application.Abstractions.Repositories;
using ScholarSync.Application.Abstractions.Services;
using ScholarSync.Domain.Entities;
using ScholarSync.Infrastructure.Data;
using ScholarSync.Infrastructure.Repositories;
using ScholarSync.Infrastructure.Services;

namespace ScholarSync.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        services.AddHttpContextAccessor();

        services.AddDbContext<ApplicationDbContext>((sp, options) =>
        {
            options.UseNpgsql(connectionString);
        });

        // Core services
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<ISmsService, MockSmsService>();
        services.AddScoped<IEmailService, MockEmailService>();

        // Unit of work
        services.AddScoped<IUnitOfWork, UnitOfWork.UnitOfWork>();

        // Concrete repositories (also satisfy IGenericRepository<T> for the same entity)
        services.AddScoped<IStudentRepository, StudentRepository>();
        services.AddScoped<IGenericRepository<Student>>(sp => sp.GetRequiredService<IStudentRepository>());
        services.AddScoped<ITeacherRepository, TeacherRepository>();
        services.AddScoped<IGenericRepository<Teacher>>(sp => sp.GetRequiredService<ITeacherRepository>());
        services.AddScoped<IStaffRepository, StaffRepository>();
        services.AddScoped<IGenericRepository<Staff>>(sp => sp.GetRequiredService<IStaffRepository>());

        // Generic repositories
        services.AddScoped<IGenericRepository<AcademicYear>, GenericRepository<AcademicYear>>();
        services.AddScoped<IGenericRepository<SchoolClass>, GenericRepository<SchoolClass>>();
        services.AddScoped<IGenericRepository<ClassSection>, GenericRepository<ClassSection>>();
        services.AddScoped<IGenericRepository<Subject>, GenericRepository<Subject>>();
        services.AddScoped<IGenericRepository<ClassSubject>, GenericRepository<ClassSubject>>();
        services.AddScoped<IGenericRepository<Teacher>, GenericRepository<Teacher>>();
        services.AddScoped<IGenericRepository<Staff>, GenericRepository<Staff>>();
        services.AddScoped<IGenericRepository<User>, GenericRepository<User>>();
        services.AddScoped<IGenericRepository<Role>, GenericRepository<Role>>();
        services.AddScoped<IGenericRepository<StudentEnrollment>, GenericRepository<StudentEnrollment>>();
        services.AddScoped<IGenericRepository<ClassTeacherAssignment>, GenericRepository<ClassTeacherAssignment>>();
        services.AddScoped<IGenericRepository<TeacherClassSubject>, GenericRepository<TeacherClassSubject>>();
        services.AddScoped<IGenericRepository<ExamType>, GenericRepository<ExamType>>();
        services.AddScoped<IGenericRepository<Exam>, GenericRepository<Exam>>();
        services.AddScoped<IGenericRepository<ExamSchedule>, GenericRepository<ExamSchedule>>();
        services.AddScoped<IGenericRepository<StudentResult>, GenericRepository<StudentResult>>();
        services.AddScoped<IGenericRepository<GradeScale>, GenericRepository<GradeScale>>();
        services.AddScoped<IGenericRepository<StudentAttendance>, GenericRepository<StudentAttendance>>();
        services.AddScoped<IGenericRepository<TeacherAttendance>, GenericRepository<TeacherAttendance>>();
        services.AddScoped<IGenericRepository<StaffAttendance>, GenericRepository<StaffAttendance>>();
        services.AddScoped<IGenericRepository<Notice>, GenericRepository<Notice>>();
        services.AddScoped<IGenericRepository<GalleryCategory>, GenericRepository<GalleryCategory>>();
        services.AddScoped<IGenericRepository<GalleryImage>, GenericRepository<GalleryImage>>();
        services.AddScoped<IGenericRepository<AdmissionApplication>, GenericRepository<AdmissionApplication>>();
        services.AddScoped<IGenericRepository<AdmissionDocument>, GenericRepository<AdmissionDocument>>();

        return services;
    }
}
