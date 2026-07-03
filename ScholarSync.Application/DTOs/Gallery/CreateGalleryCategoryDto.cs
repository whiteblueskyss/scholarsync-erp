namespace ScholarSync.Application.DTOs.Gallery;

public class CreateGalleryCategoryDto
{
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public string? CoverImageUrl { get; set; }
    public bool IsPublished { get; set; }
    public int DisplayOrder { get; set; }
}
