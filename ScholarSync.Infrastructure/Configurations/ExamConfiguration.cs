using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ScholarSync.Domain.Entities;

namespace ScholarSync.Infrastructure.Configurations;

public class ExamConfiguration : IEntityTypeConfiguration<Exam>
{
    public void Configure(EntityTypeBuilder<Exam> builder)
    {
        builder.ToTable("Exams");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
               .HasMaxLength(150)
               .IsRequired();

        builder.HasOne(x => x.ExamType)
               .WithMany(et => et.Exams)
               .HasForeignKey(x => x.ExamTypeId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.AcademicYear)
               .WithMany(ay => ay.Exams)
               .HasForeignKey(x => x.AcademicYearId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Schedules)
               .WithOne(es => es.Exam)
               .HasForeignKey(es => es.ExamId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
