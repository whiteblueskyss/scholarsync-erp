using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ScholarSync.Domain.Entities;


public class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.ToTable("Students");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.FullName)
               .HasMaxLength(100)
               .IsRequired();

        builder.Property(x => x.Email)
               .HasMaxLength(100);

        builder.Property(x => x.PhoneNumber)
               .HasMaxLength(20)
               .IsRequired();

        builder.Property(x => x.GuardianName)
               .HasMaxLength(100)
               .IsRequired();

        builder.Property(x => x.GuardianPhoneNumber)
               .HasMaxLength(20)
               .IsRequired();

        builder.Property(x => x.StudentId)
               .HasMaxLength(20)
               .IsRequired();

        builder.HasIndex(x => x.StudentId)
               .IsUnique();

        builder.Property(x => x.Class)
               .IsRequired();

        builder.Property(x => x.Section)
               .IsRequired();

        builder.Property(x => x.RollNumber)
               .HasMaxLength(20)
               .IsRequired();
    }
}

