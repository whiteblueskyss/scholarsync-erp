using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ScholarSync.Domain.Entities;

namespace ScholarSync.Infrastructure.Configurations;

public class GradeScaleConfiguration : IEntityTypeConfiguration<GradeScale>
{
    public void Configure(EntityTypeBuilder<GradeScale> builder)
    {
        builder.ToTable("GradeScales");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.GradeLetter)
               .HasMaxLength(5)
               .IsRequired();

        builder.Property(x => x.MinPercentage)
               .HasColumnType("decimal(5,2)")
               .IsRequired();

        builder.Property(x => x.MaxPercentage)
               .HasColumnType("decimal(5,2)")
               .IsRequired();

        builder.Property(x => x.GradePoint)
               .HasColumnType("decimal(4,2)")
               .IsRequired();

        builder.Property(x => x.Description)
               .HasMaxLength(100);

        builder.HasOne(x => x.AcademicYear)
               .WithMany(ay => ay.GradeScales)
               .HasForeignKey(x => x.AcademicYearId)
               .OnDelete(DeleteBehavior.SetNull);
    }
}
