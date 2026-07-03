using ScholarSync.Domain.Enums;

namespace ScholarSync.Application.DTOs.Admissions;

public class AdmissionApplicationDto
{
    public long Id { get; set; }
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
    public AdmissionStatus Status { get; set; }
    public DateOnly ApplicationDate { get; set; }
    public DateTime? ReviewDate { get; set; }
    public string? ReviewRemarks { get; set; }
    public long? ReviewedByUserId { get; set; }
    public string? ReviewedByUsername { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<AdmissionDocumentDto> Documents { get; set; } = new();
}
