using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ScholarSync.Domain.Entities;

namespace ScholarSync.Infrastructure.Configurations;

public class StudentEnrollmentConfiguration : IEntityTypeConfiguration<StudentEnrollment>
{
    public void Configure(EntityTypeBuilder<StudentEnrollment> builder)
    {
        builder.ToTable("StudentEnrollments");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.RollNumber)
               .HasMaxLength(20)
               .IsRequired();

        // A student can be enrolled only once per academic year
        builder.HasIndex(x => new { x.StudentId, x.AcademicYearId }).IsUnique();

        builder.HasOne(x => x.Student)
               .WithMany(s => s.Enrollments)
               .HasForeignKey(x => x.StudentId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.ClassSection)
               .WithMany(cs => cs.StudentEnrollments)
               .HasForeignKey(x => x.ClassSectionId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.AcademicYear)
               .WithMany(ay => ay.StudentEnrollments)
               .HasForeignKey(x => x.AcademicYearId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Attendances)
               .WithOne(a => a.StudentEnrollment)
               .HasForeignKey(a => a.StudentEnrollmentId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.Results)
               .WithOne(r => r.StudentEnrollment)
               .HasForeignKey(r => r.StudentEnrollmentId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
