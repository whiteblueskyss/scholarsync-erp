using Microsoft.EntityFrameworkCore;
using ScholarSync.Application.Abstractions.Services;
using ScholarSync.Domain.Entities;

namespace ScholarSync.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    private readonly ICurrentUserService? _currentUser;

    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options,
        ICurrentUserService? currentUser = null)
        : base(options)
    {
        _currentUser = currentUser;
    }

    // Auth
    public DbSet<Role> Roles { get; set; }
    public DbSet<User> Users { get; set; }

    // Academic Structure
    public DbSet<AcademicYear> AcademicYears { get; set; }
    public DbSet<SchoolClass> SchoolClasses { get; set; }
    public DbSet<ClassSection> ClassSections { get; set; }
    public DbSet<Subject> Subjects { get; set; }
    public DbSet<ClassSubject> ClassSubjects { get; set; }

    // People
    public DbSet<Student> Students { get; set; }
    public DbSet<Guardian> Guardians { get; set; }
    public DbSet<StudentEnrollment> StudentEnrollments { get; set; }
    public DbSet<Teacher> Teachers { get; set; }
    public DbSet<TeacherClassSubject> TeacherClassSubjects { get; set; }
    public DbSet<ClassTeacherAssignment> ClassTeacherAssignments { get; set; }
    public DbSet<Staff> Staff { get; set; }

    // Attendance
    public DbSet<StudentAttendance> StudentAttendances { get; set; }
    public DbSet<TeacherAttendance> TeacherAttendances { get; set; }
    public DbSet<StaffAttendance> StaffAttendances { get; set; }

    // Examinations & Results
    public DbSet<ExamType> ExamTypes { get; set; }
    public DbSet<Exam> Exams { get; set; }
    public DbSet<ExamSchedule> ExamSchedules { get; set; }
    public DbSet<StudentResult> StudentResults { get; set; }
    public DbSet<GradeScale> GradeScales { get; set; }

    // Content
    public DbSet<Notice> Notices { get; set; }
    public DbSet<GalleryCategory> GalleryCategories { get; set; }
    public DbSet<GalleryImage> GalleryImages { get; set; }

    // Admissions
    public DbSet<AdmissionApplication> AdmissionApplications { get; set; }
    public DbSet<AdmissionDocument> AdmissionDocuments { get; set; }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var userId = _currentUser?.UserId;

        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAt = now;
                    entry.Entity.CreatedBy = userId;
                    entry.Entity.IsDeleted = false;
                    break;

                case EntityState.Modified:
                    entry.Entity.UpdatedAt = now;
                    entry.Entity.UpdatedBy = userId;
                    // Prevent accidental overwrite of CreatedAt / CreatedBy on updates
                    entry.Property(e => e.CreatedAt).IsModified = false;
                    entry.Property(e => e.CreatedBy).IsModified = false;
                    break;
            }
        }

        return await base.SaveChangesAsync(cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        // Global soft-delete filters — exclude IsDeleted rows from all queries
        modelBuilder.Entity<Role>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<User>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<AcademicYear>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<SchoolClass>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<ClassSection>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<Subject>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<ClassSubject>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<Student>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<Guardian>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<StudentEnrollment>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<Teacher>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<TeacherClassSubject>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<ClassTeacherAssignment>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<Staff>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<StudentAttendance>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<TeacherAttendance>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<StaffAttendance>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<ExamType>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<Exam>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<ExamSchedule>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<StudentResult>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<GradeScale>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<Notice>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<GalleryCategory>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<GalleryImage>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<AdmissionApplication>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<AdmissionDocument>().HasQueryFilter(x => !x.IsDeleted);
    }
}
