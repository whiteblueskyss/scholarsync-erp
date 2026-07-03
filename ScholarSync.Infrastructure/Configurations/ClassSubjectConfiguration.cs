using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ScholarSync.Domain.Entities;

namespace ScholarSync.Infrastructure.Configurations;

public class ClassSubjectConfiguration : IEntityTypeConfiguration<ClassSubject>
{
    public void Configure(EntityTypeBuilder<ClassSubject> builder)
    {
        builder.ToTable("ClassSubjects");

        builder.HasKey(x => x.Id);

        builder.HasIndex(x => new { x.ClassId, x.SubjectId }).IsUnique();

        builder.HasOne(x => x.SchoolClass)
               .WithMany(c => c.ClassSubjects)
               .HasForeignKey(x => x.ClassId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Subject)
               .WithMany(s => s.ClassSubjects)
               .HasForeignKey(x => x.SubjectId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
