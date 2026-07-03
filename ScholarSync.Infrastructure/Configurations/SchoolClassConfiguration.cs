using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ScholarSync.Domain.Entities;

namespace ScholarSync.Infrastructure.Configurations;

public class SchoolClassConfiguration : IEntityTypeConfiguration<SchoolClass>
{
    public void Configure(EntityTypeBuilder<SchoolClass> builder)
    {
        builder.ToTable("SchoolClasses");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
               .HasMaxLength(50)
               .IsRequired();

        builder.HasIndex(x => x.ClassLevel).IsUnique();

        builder.HasMany(x => x.Sections)
               .WithOne(s => s.SchoolClass)
               .HasForeignKey(s => s.ClassId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.ClassSubjects)
               .WithOne(cs => cs.SchoolClass)
               .HasForeignKey(cs => cs.ClassId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
