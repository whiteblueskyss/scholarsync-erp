using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ScholarSync.API.Common;
using ScholarSync.API.Controllers.Base;
using ScholarSync.Application.Abstractions.Services;
using ScholarSync.Domain.Enums;
using ScholarSync.Infrastructure.Data;

namespace ScholarSync.API.Controllers;

[Authorize]
[Route("api/profile")]
public class ProfileController : BaseApiController
{
    private readonly ICurrentUserService _currentUser;
    private readonly ApplicationDbContext _db;

    public ProfileController(ICurrentUserService currentUser, ApplicationDbContext db)
    {
        _currentUser = currentUser;
        _db = db;
    }

    /// <summary>Returns the current user's profile based on their role.</summary>
    [HttpGet("me")]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Me(CancellationToken ct)
    {
        var userId = _currentUser.UserId;
        var role = _currentUser.Role;

        if (userId is null || role is null)
            return Unauthorized(ResponseModel.Fail(401, "User identity could not be resolved."));

        if (role == "Student")
        {
            var student = await _db.Students
                .AsNoTracking()
                .Where(s => s.UserId == userId)
                .Select(s => new
                {
                    s.Id,
                    s.StudentId,
                    s.FullName,
                    s.DateOfBirth,
                    Gender = s.Gender.ToString(),
                    BloodGroup = s.BloodGroup.HasValue ? s.BloodGroup.Value.ToString() : null,
                    s.Email,
                    s.PhoneNumber,
                    s.PermanentAddress,
                    s.CurrentAddress,
                    s.PhotoUrl,
                    s.AdmissionDate,
                    s.IsActive,
                    Guardians = s.Guardians
                        .Select(g => new
                        {
                            g.Id,
                            g.FullName,
                            Relationship = g.Relationship.ToString(),
                            g.PhoneNumber,
                            g.Email,
                            g.Occupation,
                            g.Address,
                            g.IsPrimary
                        })
                        .ToList(),
                    LatestEnrollment = s.Enrollments
                        .Where(e => e.IsActive)
                        .OrderByDescending(e => e.AcademicYear.StartDate)
                        .Select(e => new
                        {
                            e.Id,
                            e.RollNumber,
                            e.EnrollmentDate,
                            e.IsActive,
                            AcademicYear = new
                            {
                                e.AcademicYear.Id,
                                e.AcademicYear.Name,
                                e.AcademicYear.StartDate,
                                e.AcademicYear.EndDate
                            },
                            ClassSection = new
                            {
                                e.ClassSection.Id,
                                SectionName = e.ClassSection.SectionName.ToString(),
                                e.ClassSection.RoomNumber,
                                ClassName = e.ClassSection.SchoolClass.Name,
                                ClassLevel = e.ClassSection.SchoolClass.ClassLevel.ToString()
                            }
                        })
                        .FirstOrDefault()
                })
                .FirstOrDefaultAsync(ct);

            if (student is null)
                return NotFound(ResponseModel.Fail(404, "Student profile not found for the current user."));

            return Ok(ResponseModel.Ok(student));
        }

        if (role == "Teacher")
        {
            var teacher = await _db.Teachers
                .AsNoTracking()
                .Where(t => t.UserId == userId)
                .Select(t => new
                {
                    t.Id,
                    t.EmployeeId,
                    t.FullName,
                    t.Designation,
                    t.Email,
                    t.PhoneNumber,
                    t.DateOfBirth,
                    Gender = t.Gender.ToString(),
                    BloodGroup = t.BloodGroup.ToString(),
                    t.NationalId,
                    t.PresentAddress,
                    t.PermanentAddress,
                    t.EducationalQualification,
                    t.JoiningDate,
                    EmploymentType = t.EmploymentType.ToString(),
                    t.PhotoUrl,
                    t.IsActive
                })
                .FirstOrDefaultAsync(ct);

            if (teacher is null)
                return NotFound(ResponseModel.Fail(404, "Teacher profile not found for the current user."));

            return Ok(ResponseModel.Ok(teacher));
        }

        if (role == "Admin")
        {
            return Ok(ResponseModel.Ok(new
            {
                UserId = userId,
                Username = _currentUser.Username,
                Role = role
            }));
        }

        return BadRequest(ResponseModel.Fail(400, $"Unrecognized role: {role}."));
    }

    /// <summary>Returns the student's published exam results across all enrollments.</summary>
    [Authorize(Roles = "Student")]
    [HttpGet("my-results")]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> MyResults(CancellationToken ct)
    {
        var userId = _currentUser.UserId;
        if (userId is null)
            return Unauthorized(ResponseModel.Fail(401, "User identity could not be resolved."));

        var student = await _db.Students
            .AsNoTracking()
            .Where(s => s.UserId == userId)
            .Select(s => new { s.Id, s.StudentId, s.FullName })
            .FirstOrDefaultAsync(ct);

        if (student is null)
            return NotFound(ResponseModel.Fail(404, "Student profile not found for the current user."));

        var results = await _db.StudentResults
            .AsNoTracking()
            .Where(r => r.IsPublished && r.StudentEnrollment.StudentId == student.Id)
            .OrderByDescending(r => r.ExamSchedule.Exam.AcademicYear.StartDate)
            .ThenBy(r => r.ExamSchedule.ExamDate)
            .Select(r => new
            {
                r.Id,
                r.MarksObtained,
                r.Grade,
                r.GradePoint,
                r.Remarks,
                r.IsAbsent,
                ExamSchedule = new
                {
                    r.ExamSchedule.Id,
                    r.ExamSchedule.ExamDate,
                    r.ExamSchedule.TotalMarks,
                    r.ExamSchedule.PassMarks,
                    r.ExamSchedule.Venue,
                    Subject = new
                    {
                        r.ExamSchedule.Subject.Id,
                        r.ExamSchedule.Subject.Name,
                        r.ExamSchedule.Subject.Code
                    }
                },
                Exam = new
                {
                    r.ExamSchedule.Exam.Id,
                    r.ExamSchedule.Exam.Name,
                    ExamType = r.ExamSchedule.Exam.ExamType.Name,
                    Status = r.ExamSchedule.Exam.Status.ToString()
                },
                AcademicYear = new
                {
                    r.ExamSchedule.Exam.AcademicYear.Id,
                    r.ExamSchedule.Exam.AcademicYear.Name
                },
                Enrollment = new
                {
                    r.StudentEnrollment.Id,
                    r.StudentEnrollment.RollNumber,
                    ClassSection = new
                    {
                        r.StudentEnrollment.ClassSection.Id,
                        SectionName = r.StudentEnrollment.ClassSection.SectionName.ToString(),
                        ClassName = r.StudentEnrollment.ClassSection.SchoolClass.Name
                    }
                }
            })
            .ToListAsync(ct);

        return Ok(ResponseModel.Ok(new
        {
            Student = student,
            TotalResults = results.Count,
            Results = results
        }));
    }

    /// <summary>Returns the student's attendance records for the current active academic year.</summary>
    [Authorize(Roles = "Student")]
    [HttpGet("my-attendance")]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> MyAttendance(CancellationToken ct)
    {
        var userId = _currentUser.UserId;
        if (userId is null)
            return Unauthorized(ResponseModel.Fail(401, "User identity could not be resolved."));

        var student = await _db.Students
            .AsNoTracking()
            .Where(s => s.UserId == userId)
            .Select(s => new { s.Id, s.StudentId, s.FullName })
            .FirstOrDefaultAsync(ct);

        if (student is null)
            return NotFound(ResponseModel.Fail(404, "Student profile not found for the current user."));

        var activeYear = await _db.AcademicYears
            .AsNoTracking()
            .Where(y => y.IsActive)
            .Select(y => new { y.Id, y.Name, y.StartDate, y.EndDate })
            .FirstOrDefaultAsync(ct);

        if (activeYear is null)
            return NotFound(ResponseModel.Fail(404, "No active academic year is configured."));

        var activeEnrollment = await _db.StudentEnrollments
            .AsNoTracking()
            .Where(e => e.StudentId == student.Id && e.AcademicYearId == activeYear.Id && e.IsActive)
            .Select(e => new
            {
                e.Id,
                e.RollNumber,
                ClassSection = new
                {
                    e.ClassSection.Id,
                    SectionName = e.ClassSection.SectionName.ToString(),
                    e.ClassSection.RoomNumber,
                    ClassName = e.ClassSection.SchoolClass.Name,
                    ClassLevel = e.ClassSection.SchoolClass.ClassLevel.ToString()
                }
            })
            .FirstOrDefaultAsync(ct);

        if (activeEnrollment is null)
            return NotFound(ResponseModel.Fail(404, "No active enrollment found for the current academic year."));

        var records = await _db.StudentAttendances
            .AsNoTracking()
            .Where(a => a.StudentEnrollmentId == activeEnrollment.Id)
            .OrderByDescending(a => a.Date)
            .Select(a => new
            {
                a.Id,
                a.Date,
                Status = a.Status.ToString(),
                a.Remarks
            })
            .ToListAsync(ct);

        var summary = new
        {
            TotalDays = records.Count,
            Present = records.Count(r => r.Status == AttendanceStatus.Present.ToString()),
            Absent = records.Count(r => r.Status == AttendanceStatus.Absent.ToString()),
            Late = records.Count(r => r.Status == AttendanceStatus.Late.ToString()),
            HalfDay = records.Count(r => r.Status == AttendanceStatus.HalfDay.ToString()),
            Excused = records.Count(r => r.Status == AttendanceStatus.Excused.ToString())
        };

        return Ok(ResponseModel.Ok(new
        {
            Student = student,
            AcademicYear = activeYear,
            Enrollment = activeEnrollment,
            Summary = summary,
            Records = records
        }));
    }

    /// <summary>Returns the teacher's class-subject assignments for the current active academic year.</summary>
    [Authorize(Roles = "Teacher")]
    [HttpGet("my-schedule")]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> MySchedule(CancellationToken ct)
    {
        var userId = _currentUser.UserId;
        if (userId is null)
            return Unauthorized(ResponseModel.Fail(401, "User identity could not be resolved."));

        var teacher = await _db.Teachers
            .AsNoTracking()
            .Where(t => t.UserId == userId)
            .Select(t => new { t.Id, t.EmployeeId, t.FullName, t.Designation })
            .FirstOrDefaultAsync(ct);

        if (teacher is null)
            return NotFound(ResponseModel.Fail(404, "Teacher profile not found for the current user."));

        var activeYear = await _db.AcademicYears
            .AsNoTracking()
            .Where(y => y.IsActive)
            .Select(y => new { y.Id, y.Name, y.StartDate, y.EndDate })
            .FirstOrDefaultAsync(ct);

        if (activeYear is null)
            return NotFound(ResponseModel.Fail(404, "No active academic year is configured."));

        var assignments = await _db.TeacherClassSubjects
            .AsNoTracking()
            .Where(tcs => tcs.TeacherId == teacher.Id && tcs.AcademicYearId == activeYear.Id && tcs.IsActive)
            .OrderBy(tcs => tcs.ClassSection.SchoolClass.ClassLevel)
            .ThenBy(tcs => tcs.ClassSection.SectionName)
            .ThenBy(tcs => tcs.Subject.Name)
            .Select(tcs => new
            {
                tcs.Id,
                Subject = new
                {
                    tcs.Subject.Id,
                    tcs.Subject.Name,
                    tcs.Subject.Code,
                    tcs.Subject.IsElective
                },
                ClassSection = new
                {
                    tcs.ClassSection.Id,
                    SectionName = tcs.ClassSection.SectionName.ToString(),
                    tcs.ClassSection.RoomNumber,
                    ClassName = tcs.ClassSection.SchoolClass.Name,
                    ClassLevel = tcs.ClassSection.SchoolClass.ClassLevel.ToString()
                }
            })
            .ToListAsync(ct);

        return Ok(ResponseModel.Ok(new
        {
            Teacher = teacher,
            AcademicYear = activeYear,
            TotalAssignments = assignments.Count,
            Assignments = assignments
        }));
    }
}
