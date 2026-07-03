using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ScholarSync.Domain.Entities;

namespace ScholarSync.Infrastructure.Configurations;

public class TeacherClassSubjectConfiguration : IEntityTypeConfiguration<TeacherClassSubject>
{
    public void Configure(EntityTypeBuilder<TeacherClassSubject> builder)
    {
        builder.ToTable("TeacherClassSubjects");

        builder.HasKey(x => x.Id);

        // One teacher per subject per class section per academic year
        builder.HasIndex(x => new { x.ClassSectionId, x.SubjectId, x.AcademicYearId }).IsUnique();

        builder.HasOne(x => x.Teacher)
               .WithMany(t => t.ClassSubjectAssignments)
               .HasForeignKey(x => x.TeacherId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ClassSection)
               .WithMany(cs => cs.TeacherClassSubjects)
               .HasForeignKey(x => x.ClassSectionId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Subject)
               .WithMany(s => s.TeacherClassSubjects)
               .HasForeignKey(x => x.SubjectId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.AcademicYear)
               .WithMany(ay => ay.TeacherClassSubjects)
               .HasForeignKey(x => x.AcademicYearId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
