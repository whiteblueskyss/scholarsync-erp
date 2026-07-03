using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ScholarSync.Domain.Entities;

namespace ScholarSync.Infrastructure.Configurations;

public class ExamScheduleConfiguration : IEntityTypeConfiguration<ExamSchedule>
{
    public void Configure(EntityTypeBuilder<ExamSchedule> builder)
    {
        builder.ToTable("ExamSchedules");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.TotalMarks)
               .HasColumnType("decimal(6,2)")
               .IsRequired();

        builder.Property(x => x.PassMarks)
               .HasColumnType("decimal(6,2)")
               .IsRequired();

        builder.Property(x => x.Venue)
               .HasMaxLength(100);

        // One schedule per exam per class section per subject
        builder.HasIndex(x => new { x.ExamId, x.ClassSectionId, x.SubjectId }).IsUnique();

        builder.HasOne(x => x.Exam)
               .WithMany(e => e.Schedules)
               .HasForeignKey(x => x.ExamId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.ClassSection)
               .WithMany(cs => cs.ExamSchedules)
               .HasForeignKey(x => x.ClassSectionId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Subject)
               .WithMany(s => s.ExamSchedules)
               .HasForeignKey(x => x.SubjectId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Results)
               .WithOne(r => r.ExamSchedule)
               .HasForeignKey(r => r.ExamScheduleId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
