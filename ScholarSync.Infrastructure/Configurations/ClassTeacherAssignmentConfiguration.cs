using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ScholarSync.Domain.Entities;

namespace ScholarSync.Infrastructure.Configurations;

public class ClassTeacherAssignmentConfiguration : IEntityTypeConfiguration<ClassTeacherAssignment>
{
    public void Configure(EntityTypeBuilder<ClassTeacherAssignment> builder)
    {
        builder.ToTable("ClassTeacherAssignments");

        builder.HasKey(x => x.Id);

        // One class teacher per section per academic year
        builder.HasIndex(x => new { x.ClassSectionId, x.AcademicYearId }).IsUnique();

        builder.HasOne(x => x.Teacher)
               .WithMany(t => t.ClassTeacherAssignments)
               .HasForeignKey(x => x.TeacherId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ClassSection)
               .WithMany(cs => cs.ClassTeacherAssignments)
               .HasForeignKey(x => x.ClassSectionId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.AcademicYear)
               .WithMany(ay => ay.ClassTeacherAssignments)
               .HasForeignKey(x => x.AcademicYearId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
