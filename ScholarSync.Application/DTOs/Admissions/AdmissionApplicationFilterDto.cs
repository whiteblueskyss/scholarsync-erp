using ScholarSync.Application.Common;
using ScholarSync.Domain.Enums;

namespace ScholarSync.Application.DTOs.Admissions;

public class AdmissionApplicationFilterDto : PaginationParams
{
    public AdmissionStatus? Status { get; set; }
    public StudentClass? AppliedClass { get; set; }
    public DateOnly? From { get; set; }
    public DateOnly? To { get; set; }
}
