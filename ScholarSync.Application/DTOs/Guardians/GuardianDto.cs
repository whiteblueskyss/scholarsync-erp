using ScholarSync.Domain.Enums;

namespace ScholarSync.Application.DTOs.Guardians;

public class GuardianDto
{
    public long Id { get; set; }
    public string FullName { get; set; } = null!;
    public GuardianRelationship Relationship { get; set; }
    public string PhoneNumber { get; set; } = null!;
    public string? Email { get; set; }
    public string? Occupation { get; set; }
    public bool IsPrimary { get; set; }
}
