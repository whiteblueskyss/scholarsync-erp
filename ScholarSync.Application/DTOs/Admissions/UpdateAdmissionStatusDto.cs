using ScholarSync.Domain.Enums;

namespace ScholarSync.Application.DTOs.Admissions;

public class UpdateAdmissionStatusDto
{
    public AdmissionStatus Status { get; set; }
    public string? ReviewRemarks { get; set; }
}
