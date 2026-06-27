using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ScholarSync.Domain.Entities;

namespace ScholarSync.Infrastructure.Configurations;

public class AdmissionApplicationConfiguration : IEntityTypeConfiguration<AdmissionApplication>
{
    public void Configure(EntityTypeBuilder<AdmissionApplication> builder)
    {
        builder.ToTable("AdmissionApplications");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ApplicationNumber)
               .HasMaxLength(30)
               .IsRequired();

        builder.Property(x => x.ApplicantName)
               .HasMaxLength(150)
               .IsRequired();

        builder.Property(x => x.FatherName)
               .HasMaxLength(150)
               .IsRequired();

        builder.Property(x => x.MotherName)
               .HasMaxLength(150)
               .IsRequired();

        builder.Property(x => x.GuardianPhone)
               .HasMaxLength(20)
               .IsRequired();

        builder.Property(x => x.Email)
               .HasMaxLength(150)
               .IsRequired();

        builder.Property(x => x.PresentAddress)
               .HasMaxLength(500)
               .IsRequired();

        builder.Property(x => x.PermanentAddress)
               .HasMaxLength(500)
               .IsRequired();

        builder.Property(x => x.PreviousSchool)
               .HasMaxLength(200);

        builder.Property(x => x.PreviousGPA)
               .HasColumnType("decimal(4,2)");

        builder.Property(x => x.ReviewRemarks)
               .HasMaxLength(500);

        builder.HasIndex(x => x.ApplicationNumber).IsUnique();

        builder.HasOne(x => x.ReviewedByUser)
               .WithMany()
               .HasForeignKey(x => x.ReviewedByUserId)
               .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(x => x.Documents)
               .WithOne(d => d.Application)
               .HasForeignKey(d => d.AdmissionApplicationId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
