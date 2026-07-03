namespace ScholarSync.Application.DTOs.Subjects;

public class SubjectDto
{
    public long Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Code { get; set; }
    public string? Description { get; set; }
    public bool IsElective { get; set; }
}
