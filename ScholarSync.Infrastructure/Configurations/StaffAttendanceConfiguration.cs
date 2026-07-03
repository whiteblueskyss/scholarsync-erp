using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ScholarSync.Domain.Entities;

namespace ScholarSync.Infrastructure.Configurations;

public class StaffAttendanceConfiguration : IEntityTypeConfiguration<StaffAttendance>
{
    public void Configure(EntityTypeBuilder<StaffAttendance> builder)
    {
        builder.ToTable("StaffAttendances");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Remarks)
               .HasMaxLength(300);

        builder.HasIndex(x => new { x.StaffId, x.Date }).IsUnique();

        builder.HasOne(x => x.Staff)
               .WithMany(s => s.Attendances)
               .HasForeignKey(x => x.StaffId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
