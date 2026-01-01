using AttendanceEngine.DataService.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AttendanceEngine.Api.Controllers;

[ApiController]
[Route("api/roster")]
[Authorize]
public class RosterController(AttendanceContext context) : ControllerBase
{
    // GET /api/roster?lessonId=&sectionId=&q=
    [HttpGet]
    public async Task<IActionResult> GetRoster([FromQuery] Guid? lessonId, [FromQuery] Guid? sectionId, [FromQuery] string? q)
    {
        IQueryable<AttendanceEngine.Entities.DbSet.Users.Student> query = context.Students
            .Include(s => s.Courses)
                .ThenInclude(c => c.RepeatingSessions);

        // Filter by course
        if (lessonId.HasValue && lessonId.Value != Guid.Empty)
        {
            query = query.Where(s => s.Courses.Any(c => c.Id == lessonId.Value));
        }

        // Filter by section (repeating session)
        if (sectionId.HasValue && sectionId.Value != Guid.Empty)
        {
            query = query.Where(s => s.Courses.Any(c =>
                c.RepeatingSessions.Any(rs => rs.Id == sectionId.Value)));
        }

        // Search filter
        if (!string.IsNullOrWhiteSpace(q))
        {
            var searchTerm = q.ToLower();
            query = query.Where(s =>
                s.Name.ToLower().Contains(searchTerm) ||
                s.Username.ToLower().Contains(searchTerm));
        }

        var students = await query
            .Select(s => new
            {
                studentId = s.Username.GetHashCode(),
                fullName = s.Name,
                studentNo = s.Username,
                email = s.Email,
                lessonCode = s.Courses.FirstOrDefault() != null ? s.Courses.FirstOrDefault()!.Code : "",
                sectionCode = s.Courses.FirstOrDefault() != null && s.Courses.FirstOrDefault()!.RepeatingSessions.Any()
                    ? s.Courses.FirstOrDefault()!.RepeatingSessions.First().DayOfWeek.ToString()
                    : ""
            })
            .ToListAsync();

        return Ok(students);
    }

    // POST /api/roster
    [HttpPost]
    public async Task<IActionResult> AddToRoster([FromBody] AddToRosterRequest request)
    {
        var section = await context.RepeatingSessions
            .Include(rs => rs.Course)
                .ThenInclude(c => c.Students)
            .FirstOrDefaultAsync(rs => rs.Id == request.SectionId);

        if (section == null)
            return NotFound(new { error = "Section not found" });

        var student = await context.Students
            .FirstOrDefaultAsync(s => s.Username == request.StudentNo);

        if (student == null)
            return NotFound(new { error = "Student not found" });

        // Add student to course if not already enrolled
        if (!section.Course.Students.Any(s => s.Username == student.Username))
        {
            section.Course.Students.Add(student);
            await context.SaveChangesAsync();
        }

        return Ok(new { message = "Student added to roster" });
    }

    // DELETE /api/roster/{sectionId}/{studentId}
    [HttpDelete("{sectionId:guid}/{studentId}")]
    public async Task<IActionResult> RemoveFromRoster(Guid sectionId, string studentId)
    {
        var section = await context.RepeatingSessions
            .Include(rs => rs.Course)
                .ThenInclude(c => c.Students)
            .FirstOrDefaultAsync(rs => rs.Id == sectionId);

        if (section == null)
            return NotFound(new { error = "Section not found" });

        var student = section.Course.Students
            .FirstOrDefault(s => s.Username == studentId);

        if (student == null)
            return NotFound(new { error = "Student not found in roster" });

        section.Course.Students.Remove(student);
        await context.SaveChangesAsync();

        return Ok(new { message = "Student removed from roster" });
    }

    // POST /api/roster/import
    [HttpPost("import")]
    public async Task<IActionResult> ImportRoster([FromForm] Guid sectionId, [FromForm] IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest(new { error = "No file uploaded" });

        var section = await context.RepeatingSessions
            .Include(rs => rs.Course)
                .ThenInclude(c => c.Students)
            .FirstOrDefaultAsync(rs => rs.Id == sectionId);

        if (section == null)
            return NotFound(new { error = "Section not found" });

        int added = 0, skippedNotFound = 0, skippedDuplicate = 0;

        using (var reader = new StreamReader(file.OpenReadStream()))
        {
            string? line;
            bool isFirstLine = true;

            while ((line = await reader.ReadLineAsync()) != null)
            {
                if (isFirstLine)
                {
                    isFirstLine = false;
                    continue;
                }

                var parts = line.Split(',');
                if (parts.Length == 0) continue;

                var studentNo = parts[0].Trim();
                if (string.IsNullOrWhiteSpace(studentNo)) continue;

                if (section.Course.Students.Any(s => s.Username == studentNo))
                {
                    skippedDuplicate++;
                    continue;
                }

                var student = await context.Students
                    .FirstOrDefaultAsync(s => s.Username == studentNo);

                if (student == null)
                {
                    skippedNotFound++;
                    continue;
                }

                section.Course.Students.Add(student);
                added++;
            }
        }

        await context.SaveChangesAsync();

        return Ok(new
        {
            sectionId,
            added,
            skippedNotFound,
            skippedDuplicate
        });
    }
}

public record AddToRosterRequest(Guid SectionId, string StudentNo);

