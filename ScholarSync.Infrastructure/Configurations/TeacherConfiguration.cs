using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ScholarSync.Domain.Entities;

namespace ScholarSync.Infrastructure.Configurations;

public class TeacherConfiguration : IEntityTypeConfiguration<Teacher>
{
    public void Configure(EntityTypeBuilder<Teacher> builder)
    {
        builder.ToTable("Teachers");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.EmployeeId)
               .HasMaxLength(20)
               .IsRequired();

        builder.Property(x => x.Designation)
               .HasMaxLength(100)
               .IsRequired();

        builder.Property(x => x.FullName)
               .HasMaxLength(150)
               .IsRequired();

        builder.Property(x => x.Email)
               .HasMaxLength(150)
               .IsRequired();

        builder.Property(x => x.PhoneNumber)
               .HasMaxLength(20)
               .IsRequired();

        builder.Property(x => x.NationalId)
               .HasMaxLength(30)
               .IsRequired();

        builder.Property(x => x.PresentAddress)
               .HasMaxLength(500)
               .IsRequired();

        builder.Property(x => x.PermanentAddress)
               .HasMaxLength(500)
               .IsRequired();

        builder.Property(x => x.EducationalQualification)
               .HasMaxLength(200)
               .IsRequired();

        builder.Property(x => x.PhotoUrl)
               .HasMaxLength(500);

        builder.HasIndex(x => x.EmployeeId).IsUnique();

        builder.HasOne(x => x.User) // One teacher can have one user account
               .WithOne(u => u.Teacher) // One user account can belong to one teacher
               .HasForeignKey<Teacher>(x => x.UserId) // Set the foreign key in the Teacher entity to reference the User entity
               .OnDelete(DeleteBehavior.SetNull); // Set UserId to null if the associated user is deleted

        builder.HasMany(x => x.ClassSubjectAssignments)
               .WithOne(tcs => tcs.Teacher)
               .HasForeignKey(tcs => tcs.TeacherId) // Set the foreign key in the TeacherClassSubject entity to reference the Teacher entity
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.Attendances)
               .WithOne(a => a.Teacher)
               .HasForeignKey(a => a.TeacherId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.RecordedAttendances)
               .WithOne(a => a.RecordedByTeacher)
               .HasForeignKey(a => a.RecordedByTeacherId)
               .OnDelete(DeleteBehavior.SetNull);
    }
}
