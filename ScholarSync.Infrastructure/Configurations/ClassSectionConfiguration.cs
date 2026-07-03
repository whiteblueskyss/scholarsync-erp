using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ScholarSync.Domain.Entities;

namespace ScholarSync.Infrastructure.Configurations;

public class ClassSectionConfiguration : IEntityTypeConfiguration<ClassSection>
{
    public void Configure(EntityTypeBuilder<ClassSection> builder)
    {
        builder.ToTable("ClassSections");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.RoomNumber)
               .HasMaxLength(20);

        builder.HasIndex(x => new { x.ClassId, x.SectionName }).IsUnique();

        builder.HasOne(x => x.SchoolClass)
               .WithMany(c => c.Sections)
               .HasForeignKey(x => x.ClassId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
