using AttendanceEngine.DataService.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AttendanceEngine.Api.Controllers;

[ApiController]
[Route("api/reports")]
[Authorize]
public class ReportsController(AttendanceContext context) : ControllerBase
{
    // Teacher Reports

    // GET /api/reports/teacher/week/donut?teacherId=
    [HttpGet("teacher/week/donut")]
    public async Task<IActionResult> GetTeacherWeekStatusDonut([FromQuery] string teacherId)
    {
        var weekStart = DateTime.UtcNow.Date.AddDays(-(int)DateTime.UtcNow.DayOfWeek);
        var weekEnd = weekStart.AddDays(7);

        var staff = await context.Staffs
            .Include(s => s.Courses)
                .ThenInclude(c => c.RepeatingSessions)
                    .ThenInclude(rs => rs.Sessions)
                        .ThenInclude(s => s.Attendances)
            .Include(s => s.Courses)
                .ThenInclude(c => c.Students)
            .FirstOrDefaultAsync(s => s.Username == teacherId);

        if (staff == null)
            return NotFound(new { error = "Teacher not found" });

        var sessions = staff.Courses
            .SelectMany(c => c.RepeatingSessions)
            .SelectMany(rs => rs.Sessions)
            .Where(s => s.StartTime >= weekStart && s.StartTime < weekEnd && s.Cancellation == null)
            .ToList();

        var attendances = sessions.SelectMany(s => s.Attendances).ToList();

        var present = attendances.Count(a => a.AttendanceTime <= a.Session.StartTime.AddMinutes(15));
        var late = attendances.Count(a => a.AttendanceTime > a.Session.StartTime.AddMinutes(15));
        
        var totalExpected = sessions.Sum(s => 
            staff.Courses.First(c => c.Id == s.Course.Id).Students.Count);
        var absent = totalExpected - attendances.Count;

        return Ok(new { present, late, absent });
    }

    // GET /api/reports/teacher/by-lesson?teacherId=
    [HttpGet("teacher/by-lesson")]
    public async Task<IActionResult> GetTeacherLessonAttendance([FromQuery] string teacherId)
    {
        var staff = await context.Staffs
            .Include(s => s.Courses)
                .ThenInclude(c => c.RepeatingSessions)
                    .ThenInclude(rs => rs.Sessions)
                        .ThenInclude(s => s.Attendances)
            .Include(s => s.Courses)
                .ThenInclude(c => c.Students)
            .FirstOrDefaultAsync(s => s.Username == teacherId);

        if (staff == null)
            return NotFound(new { error = "Teacher not found" });

        var lessonStats = staff.Courses.Select(course =>
        {
            var sessions = course.RepeatingSessions
                .SelectMany(rs => rs.Sessions)
                .Where(s => s.Cancellation == null)
                .ToList();

            var attendances = sessions.SelectMany(s => s.Attendances).Count();
            var totalExpected = sessions.Count * course.Students.Count;
            var attendanceRate = totalExpected > 0 ? (double)attendances / totalExpected * 100 : 0;

            return new
            {
                lessonCode = course.Code,
                lessonName = course.Name,
                attendanceRate = Math.Round(attendanceRate, 1)
            };
        }).ToList();

        return Ok(lessonStats);
    }

    // GET /api/reports/teacher/status-stacked?teacherId=
    [HttpGet("teacher/status-stacked")]
    public async Task<IActionResult> GetTeacherLessonStatusStacked([FromQuery] string teacherId)
    {
        var staff = await context.Staffs
            .Include(s => s.Courses)
                .ThenInclude(c => c.RepeatingSessions)
                    .ThenInclude(rs => rs.Sessions)
                        .ThenInclude(s => s.Attendances)
            .Include(s => s.Courses)
                .ThenInclude(c => c.Students)
            .FirstOrDefaultAsync(s => s.Username == teacherId);

        if (staff == null)
            return NotFound(new { error = "Teacher not found" });

        var lessonStats = staff.Courses.Select(course =>
        {
            var sessions = course.RepeatingSessions
                .SelectMany(rs => rs.Sessions)
                .Where(s => s.Cancellation == null)
                .ToList();

            var attendances = sessions.SelectMany(s => s.Attendances).ToList();

            var present = attendances.Count(a => a.AttendanceTime <= a.Session.StartTime.AddMinutes(15));
            var late = attendances.Count(a => a.AttendanceTime > a.Session.StartTime.AddMinutes(15));
            var totalExpected = sessions.Count * course.Students.Count;
            var absent = totalExpected - attendances.Count;

            return new
            {
                lessonCode = course.Code,
                present,
                late,
                absent
            };
        }).ToList();

        return Ok(lessonStats);
    }

    // GET /api/reports/teacher/top-absentees?teacherId=&days=30&top=5
    [HttpGet("teacher/top-absentees")]
    public async Task<IActionResult> GetTeacherTopAbsentees(
        [FromQuery] string teacherId,
        [FromQuery] int days = 30,
        [FromQuery] int top = 5)
    {
        var cutoffDate = DateTime.UtcNow.AddDays(-days);

        var staff = await context.Staffs
            .Include(s => s.Courses)
                .ThenInclude(c => c.RepeatingSessions)
                    .ThenInclude(rs => rs.Sessions)
                        .ThenInclude(s => s.Attendances)
                            .ThenInclude(a => a.Student)
            .Include(s => s.Courses)
                .ThenInclude(c => c.Students)
            .FirstOrDefaultAsync(s => s.Username == teacherId);

        if (staff == null)
            return NotFound(new { error = "Teacher not found" });

        var allStudents = staff.Courses.SelectMany(c => c.Students).Distinct().ToList();
        var allSessions = staff.Courses
            .SelectMany(c => c.RepeatingSessions)
            .SelectMany(rs => rs.Sessions)
            .Where(s => s.StartTime >= cutoffDate && s.Cancellation == null)
            .ToList();

        var studentAbsences = allStudents.Select(student =>
        {
            var studentSessions = allSessions
                .Where(s => student.Courses.Any(c => c.Id == s.Course.Id))
                .ToList();

            var attendedSessions = studentSessions
                .Where(s => s.Attendances.Any(a => a.Student.Username == student.Username))
                .Count();

            var missedCount = studentSessions.Count - attendedSessions;

            return new
            {
                studentNo = student.Username,
                name = student.Name,
                missedCount,
                totalSessions = studentSessions.Count
            };
        })
        .Where(s => s.missedCount > 0)
        .OrderByDescending(s => s.missedCount)
        .Take(top)
        .ToList();

        return Ok(studentAbsences);
    }

    // Student Reports

    // GET /api/reports/student/summary?studentId=&days=180
    [HttpGet("student/summary")]
    public async Task<IActionResult> GetStudentSummary(
        [FromQuery] int studentId,
        [FromQuery] int days = 180)
    {
        var cutoffDate = DateTime.UtcNow.AddDays(-days);

        var student = await context.Students
            .Include(s => s.Courses)
                .ThenInclude(c => c.RepeatingSessions)
                    .ThenInclude(rs => rs.Sessions)
                        .ThenInclude(s => s.Attendances)
            .FirstOrDefaultAsync(s => s.Username == studentId.ToString());

        if (student == null)
            return NotFound(new { error = "Student not found" });

        var sessions = student.Courses
            .SelectMany(c => c.RepeatingSessions)
            .SelectMany(rs => rs.Sessions)
            .Where(s => s.StartTime >= cutoffDate && s.Cancellation == null)
            .ToList();

        var attendances = sessions
            .SelectMany(s => s.Attendances)
            .Where(a => a.Student.Username == student.Username)
            .ToList();

        var totalSessions = sessions.Count;
        var present = attendances.Count(a => a.AttendanceTime <= a.Session.StartTime.AddMinutes(15));
        var late = attendances.Count(a => a.AttendanceTime > a.Session.StartTime.AddMinutes(15));
        var absent = totalSessions - attendances.Count;

        return Ok(new
        {
            totalSessions,
            present,
            late,
            absent,
            attendanceRate = totalSessions > 0 ? Math.Round((double)attendances.Count / totalSessions * 100, 1) : 0
        });
    }

    // GET /api/reports/student/by-lesson?studentId=&days=180
    [HttpGet("student/by-lesson")]
    public async Task<IActionResult> GetStudentByLessonPct(
        [FromQuery] int studentId,
        [FromQuery] int days = 180)
    {
        var cutoffDate = DateTime.UtcNow.AddDays(-days);

        var student = await context.Students
            .Include(s => s.Courses)
                .ThenInclude(c => c.RepeatingSessions)
                    .ThenInclude(rs => rs.Sessions)
                        .ThenInclude(s => s.Attendances)
            .FirstOrDefaultAsync(s => s.Username == studentId.ToString());

        if (student == null)
            return NotFound(new { error = "Student not found" });

        var lessonStats = student.Courses.Select(course =>
        {
            var sessions = course.RepeatingSessions
                .SelectMany(rs => rs.Sessions)
                .Where(s => s.StartTime >= cutoffDate && s.Cancellation == null)
                .ToList();

            var attendances = sessions
                .SelectMany(s => s.Attendances)
                .Where(a => a.Student.Username == student.Username)
                .Count();

            var attendanceRate = sessions.Count > 0 ? (double)attendances / sessions.Count * 100 : 0;

            return new
            {
                lessonCode = course.Code,
                lessonName = course.Name,
                attendanceRate = Math.Round(attendanceRate, 1)
            };
        }).ToList();

        return Ok(lessonStats);
    }

    // GET /api/reports/student/weekly?studentId=&weeks=6
    [HttpGet("student/weekly")]
    public async Task<IActionResult> GetStudentWeekly(
        [FromQuery] int studentId,
        [FromQuery] int weeks = 6)
    {
        var student = await context.Students
            .Include(s => s.Courses)
                .ThenInclude(c => c.RepeatingSessions)
                    .ThenInclude(rs => rs.Sessions)
                        .ThenInclude(s => s.Attendances)
            .FirstOrDefaultAsync(s => s.Username == studentId.ToString());

        if (student == null)
            return NotFound(new { error = "Student not found" });

        var weeklyStats = new List<object>();
        var today = DateTime.UtcNow.Date;

        for (int i = weeks - 1; i >= 0; i--)
        {
            var weekStart = today.AddDays(-(int)today.DayOfWeek - (i * 7));
            var weekEnd = weekStart.AddDays(7);

            var sessions = student.Courses
                .SelectMany(c => c.RepeatingSessions)
                .SelectMany(rs => rs.Sessions)
                .Where(s => s.StartTime >= weekStart && s.StartTime < weekEnd && s.Cancellation == null)
                .ToList();

            var attendances = sessions
                .SelectMany(s => s.Attendances)
                .Where(a => a.Student.Username == student.Username)
                .Count();

            var attendanceRate = sessions.Count > 0 ? (double)attendances / sessions.Count * 100 : 0;

            weeklyStats.Add(new
            {
                week = $"W{weeks - i}",
                weekStart = weekStart.ToString("yyyy-MM-dd"),
                attendanceRate = Math.Round(attendanceRate, 1),
                sessions = sessions.Count,
                attended = attendances
            });
        }

        return Ok(weeklyStats);
    }
}

