using ScholarSync.Domain.Enums;

namespace ScholarSync.Application.DTOs.ClassSections;

public class UpdateClassSectionDto
{
    public Section SectionName { get; set; }
    public string? RoomNumber { get; set; }
    public int Capacity { get; set; }
}
