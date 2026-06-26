namespace ScholarSync.Domain.Entities;

public class User : BaseEntity
{
    public string Username { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public long RoleId { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime? LastLoginAt { get; set; }
    public string? ProfilePhotoUrl { get; set; }

    public Role Role { get; set; } = null!;
    public Student? Student { get; set; }
    public Teacher? Teacher { get; set; }
    public Staff? Staff { get; set; }
}
