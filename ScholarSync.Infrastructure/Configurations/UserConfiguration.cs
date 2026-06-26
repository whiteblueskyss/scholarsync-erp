using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ScholarSync.Domain.Entities;

namespace ScholarSync.Infrastructure.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Username)
               .HasMaxLength(50)
               .IsRequired();

        builder.Property(x => x.Email)
               .HasMaxLength(150)
               .IsRequired();

        builder.Property(x => x.PasswordHash)
               .HasMaxLength(256)
               .IsRequired();

        builder.Property(x => x.ProfilePhotoUrl)
               .HasMaxLength(500);

        builder.HasIndex(x => x.Username).IsUnique();
        builder.HasIndex(x => x.Email).IsUnique();

        builder.HasOne(x => x.Role) // define the relationship between User and Role
               .WithMany(r => r.Users) // specifying that a Role can have many Users
               .HasForeignKey(x => x.RoleId)
               .OnDelete(DeleteBehavior.Restrict); // Prevent deletion of a role if users are assigned to it
    }
}
