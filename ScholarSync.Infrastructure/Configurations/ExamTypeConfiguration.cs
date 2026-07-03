using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ScholarSync.Domain.Entities;

namespace ScholarSync.Infrastructure.Configurations;

public class ExamTypeConfiguration : IEntityTypeConfiguration<ExamType>
{
    public void Configure(EntityTypeBuilder<ExamType> builder)
    {
        builder.ToTable("ExamTypes");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
               .HasMaxLength(100)
               .IsRequired();

        builder.Property(x => x.Description)
               .HasMaxLength(500);

        builder.Property(x => x.TotalMarksWeightage)
               .HasColumnType("decimal(5,2)");

        builder.HasIndex(x => x.Name).IsUnique();

        builder.HasMany(x => x.Exams)
               .WithOne(e => e.ExamType)
               .HasForeignKey(e => e.ExamTypeId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
