using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ScholarSync.Domain.Entities;

namespace ScholarSync.Infrastructure.Configurations;

public class TeacherAttendanceConfiguration : IEntityTypeConfiguration<TeacherAttendance>
{
    public void Configure(EntityTypeBuilder<TeacherAttendance> builder)
    {
        builder.ToTable("TeacherAttendances");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Remarks)
               .HasMaxLength(300);

        builder.HasIndex(x => new { x.TeacherId, x.Date }).IsUnique();

        builder.HasOne(x => x.Teacher)
               .WithMany(t => t.Attendances)
               .HasForeignKey(x => x.TeacherId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
