using ScholarSync.Domain.Enums;

namespace ScholarSync.Application.DTOs.ClassSections;

public class CreateClassSectionDto
{
    public long ClassId { get; set; }
    public Section SectionName { get; set; }
    public string? RoomNumber { get; set; }
    public int Capacity { get; set; }
}
