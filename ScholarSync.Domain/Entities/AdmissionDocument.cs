namespace ScholarSync.Domain.Entities;

public class AdmissionDocument : BaseEntity
{
    public long AdmissionApplicationId { get; set; }

    public string DocumentName { get; set; } = null!;
    public string DocumentUrl { get; set; } = null!;
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

    public AdmissionApplication Application { get; set; } = null!;
}
