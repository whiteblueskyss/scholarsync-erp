using ScholarSync.Domain.Enums;

namespace ScholarSync.Application.DTOs.Exams;

public class UpdateExamStatusDto
{
    public ExamStatus Status { get; set; }
}
