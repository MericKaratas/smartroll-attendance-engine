using AttendanceEngine.DataService.Repositories.Common;
using AttendanceEngine.Entities.DbSet.Schedule;
using AttendanceEngine.Services.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AttendanceEngine.Services.Services;

public class SessionService(IUnitOfWork unitOfWork): ISessionService
{
    public async Task<(bool Status, string Message, Guid? SessionId)> CreateSession(Guid classroomId, Guid courseId, DateTime startTime, DateTime endTime)
    {
        var overlappingSessions = await unitOfWork.Sessions.Table
            .Include(s => s.Classroom)
            .AsQueryable()
            .Where(s => s.Classroom.Id == classroomId &&
                        !s.IsCancelled &&
                        s.StartTime < endTime &&
                        s.EndTime > startTime
            ).AnyAsync();
        
        if (overlappingSessions)
            return (false, "Session conflicts with existing sessions in the classroom.", null);
        
        var course = await unitOfWork.Courses.GetByKey(courseId);
        if (course == null) return (false, "Course not found", null);
        
        var classroom = await unitOfWork.Classrooms.GetByKey(classroomId);
        if (classroom == null) return (false, "Classroom not found", null);

        var session = new Session
        {
            Id = Guid.NewGuid(),
            Classroom = classroom,
            Course = course,
            StartTime = startTime,
            EndTime = endTime,
            IsCancelled = false
        };
        
        await unitOfWork.Sessions.Add(session);
        var result = await unitOfWork.CommitAsync();
        
        return result ? (true, "Successfully created session", session.Id) : (false, "Failed to create session", null);
    }

    public async Task<(bool Status, string Message)> CancelSession(Guid sessionId, string reason)
    {
        var session = await unitOfWork.Sessions.GetByKey(sessionId);
        
        if (session == null) return (false, "Session not found");
        
        if (session.IsCancelled) return (false, "Session is already cancelled");

        if (session.EndTime < DateTime.UtcNow) return (false, "Session has already ended");

        session.IsCancelled = true;
        await unitOfWork.Sessions.Update(session);

        var result = await unitOfWork.CommitAsync();
        
        return result ? (true, "Session cancelled successfully") : (false, "Failed to cancel session");
    }

    public async Task<(bool Status, string Message, ICollection<Guid>? sessions)> GetAll(string username)
    {
        var studentSessions = await unitOfWork.Sessions.Table
            .Include(s => s.Course)
            .ThenInclude(c => c.Students)
            .AsQueryable()
            .Where(s => s.Course.Students.Any(u => u.Username == username))
            .ToListAsync();

        if (studentSessions.Count == 0)
            return (true, "No sessions found", []);
        
        var sessionIds = studentSessions.Select(s => s.Id).ToList();
        
        return (true, "Successfully retrieved sessions", sessionIds);
    }

    public async Task<(bool Status, string Message, Guid? sessionId)> GetNext(string username)
    {
        try
        {
            var studentSessions = await unitOfWork.Sessions.Table
                .Include(s => s.Course)
                .ThenInclude(c => c.Students)
                .AsQueryable()
                .Where(s => s.Course.Students.Any(u => u.Username == username))
                .OrderBy(s => s.StartTime)
                .FirstAsync();
            
            return (true, "Successfully retrieved next session", studentSessions.Id);
        }
        catch (Exception e)
        {
            return (false, "Failed to retrieve next session", null);
        }
    }
}