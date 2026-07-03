using ScholarSync.Domain.Enums;

namespace ScholarSync.Application.DTOs.Staff;

public class StaffDto
{
    public long Id { get; set; }
    public string EmployeeId { get; set; } = null!;
    public long? UserId { get; set; }
    public string FullName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
    public DateOnly DateOfBirth { get; set; }
    public Gender Gender { get; set; }
    public string Designation { get; set; } = null!;
    public string? Department { get; set; }
    public DateOnly JoiningDate { get; set; }
    public EmploymentType EmploymentType { get; set; }
    public string NationalId { get; set; } = null!;
    public string PresentAddress { get; set; } = null!;
    public string PermanentAddress { get; set; } = null!;
    public string? PhotoUrl { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
