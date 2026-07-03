using ScholarSync.Domain.Enums;

namespace ScholarSync.Application.DTOs.SchoolClasses;

public class CreateSchoolClassDto
{
    public string Name { get; set; } = null!;
    public StudentClass ClassLevel { get; set; }
    public int Capacity { get; set; }
}
