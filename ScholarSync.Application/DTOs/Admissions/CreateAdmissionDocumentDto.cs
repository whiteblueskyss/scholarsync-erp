namespace ScholarSync.Application.DTOs.Admissions;

public class CreateAdmissionDocumentDto
{
    public long AdmissionApplicationId { get; set; }
    public string DocumentName { get; set; } = null!;
    public string DocumentUrl { get; set; } = null!;
}
