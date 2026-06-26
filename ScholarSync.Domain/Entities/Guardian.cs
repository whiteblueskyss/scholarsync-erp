using ScholarSync.Domain.Enums;

namespace ScholarSync.Domain.Entities;

public class Guardian : BaseEntity
{
    public long StudentId { get; set; }

    public string FullName { get; set; } = null!;
    public GuardianRelationship Relationship { get; set; }
    public string PhoneNumber { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string? Occupation { get; set; }
    public string? NationalId { get; set; }
    public string? Address { get; set; }
    public bool IsPrimary { get; set; }

    public Student Student { get; set; } = null!;
}
