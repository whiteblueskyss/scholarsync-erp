namespace ScholarSync.Domain.Entities;

public class ExamType : BaseEntity
{
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public decimal? TotalMarksWeightage { get; set; }

    public ICollection<Exam> Exams { get; set; } = new List<Exam>();
}
