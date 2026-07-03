using ScholarSync.Domain.Enums;

namespace ScholarSync.Application.DTOs.Notices;

public class NoticeDto
{
    public long Id { get; set; }
    public string Title { get; set; } = null!;
    public string Content { get; set; } = null!;
    public DateOnly? PublishedDate { get; set; }
    public DateOnly? ExpiryDate { get; set; }
    public NoticeTarget Target { get; set; }
    public string? AttachmentUrl { get; set; }
    public string? CreatedByUsername { get; set; }
    public DateTime CreatedAt { get; set; }
}
