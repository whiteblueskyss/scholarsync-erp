using ScholarSync.Domain.Enums;

namespace ScholarSync.Domain.Entities;

public class Staff : BaseEntity
{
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
    public string? PhotoUrl { get; set; } = null!;
    public bool IsActive { get; set; } = true;

    public User? User { get; set; }
    public ICollection<StaffAttendance> Attendances { get; set; } = new List<StaffAttendance>();
}
