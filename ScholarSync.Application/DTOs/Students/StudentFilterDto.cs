using ScholarSync.Application.Common;
using ScholarSync.Domain.Enums;

namespace ScholarSync.Application.DTOs.Students;

public class StudentFilterDto : PaginationParams
{
    public string? SearchTerm { get; set; }
    public bool? IsActive { get; set; }
    public Gender? Gender { get; set; }
    public DateOnly? AdmissionDateFrom { get; set; }
    public DateOnly? AdmissionDateTo { get; set; }
    public string? SortBy { get; set; }
    public bool SortDescending { get; set; }
}
