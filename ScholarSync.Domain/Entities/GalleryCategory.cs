namespace ScholarSync.Domain.Entities;

public class GalleryCategory : BaseEntity
{
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public string? CoverImageUrl { get; set; }
    public bool IsPublished { get; set; }
    public int DisplayOrder { get; set; }

    public ICollection<GalleryImage> Images { get; set; } = new List<GalleryImage>();
}
