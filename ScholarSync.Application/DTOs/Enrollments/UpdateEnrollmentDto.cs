namespace ScholarSync.Application.DTOs.Enrollments;

public class UpdateEnrollmentDto
{
    public string RollNumber { get; set; } = null!;
    public bool IsActive { get; set; }
}
