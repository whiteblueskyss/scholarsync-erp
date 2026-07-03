namespace ScholarSync.Application.DTOs.Admissions;

public class AdmissionDocumentDto
{
    public long Id { get; set; }
    public long AdmissionApplicationId { get; set; }
    public string DocumentName { get; set; } = null!;
    public string DocumentUrl { get; set; } = null!;
    public DateTime UploadedAt { get; set; }
}
