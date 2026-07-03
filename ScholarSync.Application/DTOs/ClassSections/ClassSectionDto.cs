using ScholarSync.Domain.Enums;

namespace ScholarSync.Application.DTOs.ClassSections;

public class ClassSectionDto
{
    public long Id { get; set; }
    public long ClassId { get; set; }
    public string ClassName { get; set; } = null!;
    public Section SectionName { get; set; }
    public string? RoomNumber { get; set; }
    public int Capacity { get; set; }
}
