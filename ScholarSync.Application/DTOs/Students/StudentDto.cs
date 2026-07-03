using ScholarSync.Application.DTOs.Guardians;
using ScholarSync.Domain.Enums;

namespace ScholarSync.Application.DTOs.Students;

public class StudentDto
{
    public long Id { get; set; }
    public string StudentId { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public DateOnly DateOfBirth { get; set; }
    public int Age
    {
        get
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            var age = today.Year - DateOfBirth.Year;
            // Subtract one year if the birthday hasn't occurred yet this calendar year.
            if (DateOfBirth.AddYears(age) > today)
                age--;
            return age;
        }
    }
    public Gender Gender { get; set; }
    public BloodGroup? BloodGroup { get; set; }
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public string? NationalId { get; set; }
    public string? PermanentAddress { get; set; }
    public string? CurrentAddress { get; set; }
    public string? PhotoUrl { get; set; }
    public DateOnly AdmissionDate { get; set; }
    public bool IsActive { get; set; }
    public List<GuardianDto> Guardians { get; set; } = new();
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
