using ScholarSync.Domain.Enums;

namespace ScholarSync.Application.DTOs.Students;

public class UpdateStudentDto
{
    public string FullName { get; set; } = null!;
    public DateOnly DateOfBirth { get; set; }
    public Gender Gender { get; set; }
    public BloodGroup? BloodGroup { get; set; }
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public string? NationalId { get; set; }
    public string? PermanentAddress { get; set; }
    public string? CurrentAddress { get; set; }
    public bool IsActive { get; set; }
}
