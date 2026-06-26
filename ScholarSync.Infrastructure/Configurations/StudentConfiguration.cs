using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ScholarSync.Domain.Entities;

namespace ScholarSync.Infrastructure.Configurations;

public class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.ToTable("Students");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.StudentId)
               .HasMaxLength(20)
               .IsRequired();

        builder.Property(x => x.FullName)
               .HasMaxLength(150)
               .IsRequired();

        builder.Property(x => x.Email)
               .HasMaxLength(150);

        builder.Property(x => x.PhoneNumber)
               .HasMaxLength(20);

        builder.Property(x => x.BirthCertificateId)
               .HasMaxLength(30);

        builder.Property(x => x.PermanentAddress)
               .HasMaxLength(500);

        builder.Property(x => x.CurrentAddress)
               .HasMaxLength(500);

        builder.Property(x => x.PhotoUrl)
               .HasMaxLength(500);

        builder.HasIndex(x => x.StudentId).IsUnique();

        builder.HasOne(x => x.User)
               .WithOne(u => u.Student)
               .HasForeignKey<Student>(x => x.UserId) // Assuming UserId is the foreign key in Student entity
               .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(x => x.AdmissionApplication)
               .WithOne(a => a.Student)
               .HasForeignKey<Student>(x => x.AdmissionApplicationId)
               .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(x => x.Guardians)
               .WithOne(g => g.Student)
               .HasForeignKey(g => g.StudentId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.Enrollments)
               .WithOne(e => e.Student)
               .HasForeignKey(e => e.StudentId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
