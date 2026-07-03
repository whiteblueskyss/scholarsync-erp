namespace ScholarSync.Application.DTOs.AcademicYears;

public class CreateAcademicYearDto
{
    public string Name { get; set; } = null!;
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
}
