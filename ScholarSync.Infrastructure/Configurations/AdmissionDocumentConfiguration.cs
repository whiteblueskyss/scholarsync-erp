using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ScholarSync.Domain.Entities;

namespace ScholarSync.Infrastructure.Configurations;

public class AdmissionDocumentConfiguration : IEntityTypeConfiguration<AdmissionDocument>
{
    public void Configure(EntityTypeBuilder<AdmissionDocument> builder)
    {
        builder.ToTable("AdmissionDocuments");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.DocumentName)
               .HasMaxLength(200)
               .IsRequired();

        builder.Property(x => x.DocumentUrl)
               .HasMaxLength(500)
               .IsRequired();

        builder.HasOne(x => x.Application)
               .WithMany(a => a.Documents)
               .HasForeignKey(x => x.AdmissionApplicationId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
