using ScholarSync.Domain.Enums;

namespace ScholarSync.Domain.Entities;

public class Student : BaseEntity
{
    public string StudentId { get; set; } = null!;
    public long? UserId { get; set; }
    public long? AdmissionApplicationId { get; set; }
    public string FullName { get; set; } = null!;
    public DateOnly DateOfBirth { get; set; }
    public Gender Gender { get; set; }
    public BloodGroup? BloodGroup { get; set; }
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public string? BirthCertificateId { get; set; }
    public string? PermanentAddress { get; set; }
    public string? CurrentAddress { get; set; }
    public string? PhotoUrl { get; set; }
    public DateOnly AdmissionDate { get; set; }
    public bool IsActive { get; set; } = true;

    public User? User { get; set; }
    public AdmissionApplication? AdmissionApplication { get; set; }
    public ICollection<Guardian> Guardians { get; set; } = new List<Guardian>();
    public ICollection<StudentEnrollment> Enrollments { get; set; } = new List<StudentEnrollment>();
}
