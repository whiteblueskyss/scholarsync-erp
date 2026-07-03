using ScholarSync.Application.Common;
using ScholarSync.Domain.Enums;

namespace ScholarSync.Application.DTOs.Notices;

public class NoticeFilterDto : PaginationParams
{
    public NoticeTarget? Target { get; set; }
    public bool? IsActive { get; set; }
    public string? SearchTerm { get; set; }
}
