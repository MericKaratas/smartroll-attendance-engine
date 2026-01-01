using AttendanceEngine.DataService.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AttendanceEngine.Api.Controllers;

[ApiController]
[Route("api/schedule")]
[Authorize]
public class ScheduleController(AttendanceContext context) : ControllerBase
{
    // GET /api/schedule/student/{studentId}
    [HttpGet("student/{studentId}")]
    public async Task<IActionResult> GetStudentSchedule(string studentId)
    {
        var student = await context.Students
            .Include(s => s.Courses)
                .ThenInclude(c => c.RepeatingSessions)
                    .ThenInclude(rs => rs.Classroom)
            .FirstOrDefaultAsync(s => s.Username == studentId);

        if (student == null)
            return NotFound(new { error = "Student not found" });

        var schedule = student.Courses
            .SelectMany(course => course.RepeatingSessions.Select(rs => new
            {
                day = (int)rs.DayOfWeek == 0 ? 7 : (int)rs.DayOfWeek,
                start = rs.StartTime.Hour * 60 + rs.StartTime.Minute,
                end = rs.EndTime.Hour * 60 + rs.EndTime.Minute,
                lessonCode = course.Code,
                section = $"{rs.DayOfWeek} {rs.StartTime:hh\\:mm}",
                location = rs.Classroom?.Code
            }))
            .OrderBy(s => s.day)
            .ThenBy(s => s.start)
            .ToList();

        return Ok(schedule);
    }

    // GET /api/schedule/teacher/{teacherId}
    [HttpGet("teacher/{teacherId}")]
    public async Task<IActionResult> GetTeacherSchedule(string teacherId)
    {
        var staff = await context.Staffs
            .Include(s => s.Courses)
                .ThenInclude(c => c.RepeatingSessions)
                    .ThenInclude(rs => rs.Classroom)
            .FirstOrDefaultAsync(s => s.Username == teacherId);

        if (staff == null)
            return NotFound(new { error = "Teacher not found" });

        var schedule = staff.Courses
            .SelectMany(course => course.RepeatingSessions.Select(rs => new
            {
                day = (int)rs.DayOfWeek == 0 ? 7 : (int)rs.DayOfWeek,
                start = rs.StartTime.Hour * 60 + rs.StartTime.Minute,
                end = rs.EndTime.Hour * 60 + rs.EndTime.Minute,
                lessonCode = course.Code,
                section = $"{rs.DayOfWeek} {rs.StartTime:hh\\:mm}",
                location = rs.Classroom?.Code
            }))
            .OrderBy(s => s.day)
            .ThenBy(s => s.start)
            .ToList();

        return Ok(schedule);
    }

    // GET /api/schedule/section/{sectionId}
    [HttpGet("section/{sectionId:guid}")]
    public async Task<IActionResult> GetSectionSchedule(Guid sectionId)
    {
        var section = await context.RepeatingSessions
            .Include(rs => rs.Course)
            .Include(rs => rs.Classroom)
            .FirstOrDefaultAsync(rs => rs.Id == sectionId);

        if (section == null)
            return NotFound(new { error = "Section not found" });

        var schedule = new[]
        {
            new
            {
                day = (int)section.DayOfWeek == 0 ? 7 : (int)section.DayOfWeek,
                start = section.StartTime.Hour * 60 + section.StartTime.Minute,
                end = section.EndTime.Hour * 60 + section.EndTime.Minute,
                lessonCode = section.Course.Code,
                section = $"{section.DayOfWeek} {section.StartTime:hh\\:mm}",
                location = section.Classroom?.Code
            }
        };

        return Ok(schedule);
    }
}

