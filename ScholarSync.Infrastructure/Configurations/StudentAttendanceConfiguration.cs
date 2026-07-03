using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ScholarSync.Domain.Entities;

namespace ScholarSync.Infrastructure.Configurations;

public class StudentAttendanceConfiguration : IEntityTypeConfiguration<StudentAttendance>
{
    public void Configure(EntityTypeBuilder<StudentAttendance> builder)
    {
        builder.ToTable("StudentAttendances");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Remarks)
               .HasMaxLength(300);

        // One attendance record per student per day
        builder.HasIndex(x => new { x.StudentEnrollmentId, x.Date }).IsUnique();

        builder.HasOne(x => x.StudentEnrollment)
               .WithMany(e => e.Attendances)
               .HasForeignKey(x => x.StudentEnrollmentId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.ClassSection)
               .WithMany(cs => cs.StudentAttendances)
               .HasForeignKey(x => x.ClassSectionId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.RecordedByTeacher)
               .WithMany(t => t.RecordedAttendances)
               .HasForeignKey(x => x.RecordedByTeacherId)
               .OnDelete(DeleteBehavior.SetNull);
    }
}
