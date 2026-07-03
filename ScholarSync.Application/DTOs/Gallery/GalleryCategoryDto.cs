namespace ScholarSync.Application.DTOs.Gallery;

public class GalleryCategoryDto
{
    public long Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public string? CoverImageUrl { get; set; }
    public bool IsPublished { get; set; }
    public int DisplayOrder { get; set; }
    public int ImageCount { get; set; }
    public DateTime CreatedAt { get; set; }
}
