using ScholarSync.Application.Common;
using ScholarSync.Domain.Enums;

namespace ScholarSync.Application.DTOs.Teachers;

public class TeacherFilterDto : PaginationParams
{
    public string? SearchTerm { get; set; }
    public bool? IsActive { get; set; }
    public EmploymentType? EmploymentType { get; set; }
}
