using ScholarSync.Domain.Enums;

namespace ScholarSync.Domain.Entities;

public class Student : BaseEntity
{
    public required string StudentId { get; set; }
    public required string FullName { get; set; }
    public required string Email { get; set; }
    public StudentClass Class { get; set; }
    public Section Section { get; set; }
    public required string RollNumber { get; set; }
    public required string PhoneNumber { get; set; }
    public required string GuardianName { get; set; }
    public required string GuardianPhoneNumber { get; set; } 
    public string? PhotoUrl { get; set; }
    public bool IsActive { get; set; } = true;
}
