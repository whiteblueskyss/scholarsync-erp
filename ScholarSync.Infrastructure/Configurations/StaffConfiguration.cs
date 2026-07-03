using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ScholarSync.Domain.Entities;

namespace ScholarSync.Infrastructure.Configurations;

public class StaffConfiguration : IEntityTypeConfiguration<Staff>
{
    public void Configure(EntityTypeBuilder<Staff> builder)
    {
        builder.ToTable("Staff");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.EmployeeId)
               .HasMaxLength(20)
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

        builder.Property(x => x.Designation)
               .HasMaxLength(100)
               .IsRequired();

        builder.Property(x => x.Department)
               .HasMaxLength(100);

        builder.Property(x => x.NationalId)
               .HasMaxLength(30)
               .IsRequired();

        builder.Property(x => x.PresentAddress)
               .HasMaxLength(500)
               .IsRequired();

        builder.Property(x => x.PermanentAddress)
               .HasMaxLength(500)
               .IsRequired();

        builder.Property(x => x.PhotoUrl)
               .HasMaxLength(500);

        builder.HasIndex(x => x.EmployeeId).IsUnique();

        builder.HasOne(x => x.User)
               .WithOne(u => u.Staff)
               .HasForeignKey<Staff>(x => x.UserId)
               .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(x => x.Attendances)
               .WithOne(a => a.Staff)
               .HasForeignKey(a => a.StaffId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
