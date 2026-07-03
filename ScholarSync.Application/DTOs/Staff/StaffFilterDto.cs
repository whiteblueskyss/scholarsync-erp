using ScholarSync.Application.Common;
using ScholarSync.Domain.Enums;

namespace ScholarSync.Application.DTOs.Staff;

public class StaffFilterDto : PaginationParams
{
    public string? SearchTerm { get; set; }
    public bool? IsActive { get; set; }
    public EmploymentType? EmploymentType { get; set; }
}
