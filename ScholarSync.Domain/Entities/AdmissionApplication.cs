using ScholarSync.Domain.Enums;

namespace ScholarSync.Domain.Entities;

public class AdmissionApplication : BaseEntity
{
    public long? ReviewedByUserId { get; set; }
    public string ApplicationNumber { get; set; } = null!;
    public string ApplicantName { get; set; } = null!;
    public DateOnly DateOfBirth { get; set; }
    public Gender Gender { get; set; }
    public string FatherName { get; set; } = null!;
    public string MotherName { get; set; } = null!;
    public string GuardianPhone { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string PresentAddress { get; set; } = null!;
    public string PermanentAddress { get; set; } = null!;
    public StudentClass AppliedClass { get; set; }
    public string? PreviousSchool { get; set; }
    public decimal? PreviousGPA { get; set; }
    public AdmissionStatus Status { get; set; } = AdmissionStatus.Pending;
    public DateOnly ApplicationDate { get; set; }
    public DateTime? ReviewDate { get; set; }
    public string? ReviewRemarks { get; set; }

    public User? ReviewedByUser { get; set; }
    public Student? Student { get; set; }
    public ICollection<AdmissionDocument> Documents { get; set; } = new List<AdmissionDocument>();
}
