using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ScholarSync.Domain.Entities;

namespace ScholarSync.Infrastructure.Configurations;

public class StudentResultConfiguration : IEntityTypeConfiguration<StudentResult>
{
    public void Configure(EntityTypeBuilder<StudentResult> builder)
    {
        builder.ToTable("StudentResults");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.MarksObtained)
               .HasColumnType("decimal(6,2)");

        builder.Property(x => x.GradePoint)
               .HasColumnType("decimal(4,2)");

        builder.Property(x => x.Grade)
               .HasMaxLength(5);

        builder.Property(x => x.Remarks)
               .HasMaxLength(300);

        // One result per student per exam schedule
        builder.HasIndex(x => new { x.StudentEnrollmentId, x.ExamScheduleId }).IsUnique();

        builder.HasOne(x => x.StudentEnrollment)
               .WithMany(e => e.Results)
               .HasForeignKey(x => x.StudentEnrollmentId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.ExamSchedule)
               .WithMany(es => es.Results)
               .HasForeignKey(x => x.ExamScheduleId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
