namespace ScholarSync.Application.DTOs.Gallery;

public class CreateGalleryImageDto
{
    public long CategoryId { get; set; }
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public string ImageUrl { get; set; } = null!;
    public DateOnly? TakenDate { get; set; }
    public bool IsPublished { get; set; }
    public int DisplayOrder { get; set; }
}
