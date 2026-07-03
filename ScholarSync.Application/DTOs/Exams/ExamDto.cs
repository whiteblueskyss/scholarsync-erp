using ScholarSync.Domain.Enums;

namespace ScholarSync.Application.DTOs.Exams;

public class ExamDto
{
    public long Id { get; set; }
    public string ExamTypeName { get; set; } = null!;
    public string AcademicYearName { get; set; } = null!;
    public string Name { get; set; } = null!;
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public ExamStatus Status { get; set; }
    public bool IsResultPublished { get; set; }
}
