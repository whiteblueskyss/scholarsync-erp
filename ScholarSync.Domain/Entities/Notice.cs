using ScholarSync.Domain.Enums;

namespace ScholarSync.Domain.Entities;

public class Notice : BaseEntity
{
    public long? CreatedByUserId { get; set; }

    public string Title { get; set; } = null!;
    public string Content { get; set; } = null!;
    public DateOnly? PublishedDate { get; set; }
    public DateOnly? ExpiryDate { get; set; }
    public NoticeTarget Target { get; set; } = NoticeTarget.All;
    public string? AttachmentUrl { get; set; }

    public User? CreatedByUser { get; set; }
}
