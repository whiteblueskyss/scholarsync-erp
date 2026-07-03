namespace ScholarSync.Application.DTOs.AcademicYears;

public class AcademicYearDto
{
    public long Id { get; set; }
    public string Name { get; set; } = null!;
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public bool IsActive { get; set; }
}
