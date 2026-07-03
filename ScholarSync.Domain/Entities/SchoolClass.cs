using ScholarSync.Domain.Enums;

namespace ScholarSync.Domain.Entities;

public class SchoolClass : BaseEntity
{
    public string Name { get; set; } = null!;
    public StudentClass ClassLevel { get; set; }
    public int Capacity { get; set; }

    public ICollection<ClassSection> Sections { get; set; } = new List<ClassSection>();
    public ICollection<ClassSubject> ClassSubjects { get; set; } = new List<ClassSubject>();
}
