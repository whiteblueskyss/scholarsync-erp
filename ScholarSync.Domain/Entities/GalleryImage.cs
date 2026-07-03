namespace ScholarSync.Domain.Entities;

public class GalleryImage : BaseEntity
{
    public long CategoryId { get; set; }

    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public string ImageUrl { get; set; } = null!;
    public DateOnly? TakenDate { get; set; }
    public bool IsPublished { get; set; }
    public int DisplayOrder { get; set; }

    public GalleryCategory Category { get; set; } = null!;
}
