using AttendanceEngine.DataService.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AttendanceEngine.Api.Controllers;

[ApiController]
[Route("api/lessons")]
[Authorize]
public class LessonsController(AttendanceContext context) : ControllerBase
{
    // GET /api/lessons - Tüm dersleri listele
    [HttpGet]
    public async Task<IActionResult> GetLessons()
    {
        var courses = await context.Courses
            .Select(c => new
            {
                id = c.Id,
                lessonCode = c.Code,
                lessonName = c.Name
            })
            .ToListAsync();

        return Ok(courses);
    }

    // GET /api/lessons/{lessonId}/sections - Dersin şubelerini listele
    [HttpGet("{lessonId:guid}/sections")]
    public async Task<IActionResult> GetSections(Guid lessonId)
    {
        var sections = await context.RepeatingSessions
            .Where(rs => rs.Course.Id == lessonId)
            .Include(rs => rs.Classroom)
            .Select(rs => new
            {
                id = rs.Id,
                sectionCode = $"{rs.DayOfWeek} {rs.StartTime:hh\\:mm}",
                location = rs.Classroom != null ? rs.Classroom.Code : null
            })
            .ToListAsync();

        return Ok(sections);
    }

    // GET /api/students/{studentId}/lessons - Öğrencinin derslerini listele
    [HttpGet("~/api/students/{studentId}/lessons")]
    public async Task<IActionResult> GetStudentLessons(string studentId)
    {
        var student = await context.Students
            .Include(s => s.Courses)
                .ThenInclude(c => c.RepeatingSessions)
                    .ThenInclude(rs => rs.Sessions)
                        .ThenInclude(s => s.Attendances)
            .FirstOrDefaultAsync(s => s.Username == studentId);

        if (student == null)
            return NotFound(new { error = "Student not found" });

        var lessons = student.Courses.Select(course =>
        {
            var allSessions = course.RepeatingSessions
                .SelectMany(rs => rs.Sessions)
                .Where(s => s.Cancellation == null)
                .ToList();

            var studentAttendances = allSessions
                .SelectMany(s => s.Attendances)
                .Where(a => a.Student.Username == studentId)
                .ToList();

            var totalSessions = allSessions.Count;
            var attended = studentAttendances.Count;
            var missed = totalSessions - attended;

            return new
            {
                id = course.Id,
                name = course.Name,
                totalSessions,
                attended,
                missed,
                weeks = new List<object>()
            };
        }).ToList();

        return Ok(lessons);
    }

    // GET /api/teachers/{teacherId}/lessons - Öğretmenin derslerini listele
    [HttpGet("~/api/teachers/{teacherId}/lessons")]
    public async Task<IActionResult> GetTeacherLessons(string teacherId)
    {
        var staff = await context.Staffs
            .Include(s => s.Courses)
            .FirstOrDefaultAsync(s => s.Username == teacherId);

        if (staff == null)
            return NotFound(new { error = "Teacher not found" });

        var lessons = staff.Courses.Select(course => new
        {
            id = course.Id,
            lessonCode = course.Code,
            lessonName = course.Name
        }).ToList();

        return Ok(lessons);
    }

    // GET /api/teachers/{teacherId}/lesson-rosters - Öğretmenin dersleri + roster
    [HttpGet("~/api/teachers/{teacherId}/lesson-rosters")]
    public async Task<IActionResult> GetTeacherLessonsWithRoster(string teacherId)
    {
        var staff = await context.Staffs
            .Include(s => s.Courses)
                .ThenInclude(c => c.Students)
            .Include(s => s.Courses)
                .ThenInclude(c => c.RepeatingSessions)
                    .ThenInclude(rs => rs.Sessions)
                        .ThenInclude(s => s.Attendances)
                            .ThenInclude(a => a.Student)
            .FirstOrDefaultAsync(s => s.Username == teacherId);

        if (staff == null)
            return NotFound(new { error = "Teacher not found" });

        var lessonsWithRoster = staff.Courses.Select(course =>
        {
            var allSessions = course.RepeatingSessions
                .SelectMany(rs => rs.Sessions)
                .Where(s => s.Cancellation == null)
                .ToList();

            var totalSessions = allSessions.Count;

            var roster = course.Students.Select(student =>
            {
                var studentAttendances = allSessions
                    .SelectMany(s => s.Attendances)
                    .Where(a => a.Student.Username == student.Username)
                    .ToList();

                var attended = studentAttendances.Count;
                var lastAttendance = studentAttendances.LastOrDefault();

                var status = attended == 0 ? "Absent" :
                    lastAttendance != null && lastAttendance.AttendanceTime <= lastAttendance.Session.StartTime.AddMinutes(15)
                        ? "Present" : "Late";

                return new
                {
                    id = student.Username,
                    name = student.Name,
                    status,
                    attended
                };
            }).ToList();

            var totalAttended = roster.Sum(r => r.attended);
            var totalMissed = (totalSessions * course.Students.Count) - totalAttended;

            return new
            {
                id = course.Id,
                name = course.Name,
                totalSessions,
                attended = totalAttended,
                missed = totalMissed,
                roster
            };
        }).ToList();

        return Ok(lessonsWithRoster);
    }
}

