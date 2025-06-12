using AttendanceEngine.DataService.Repositories.Common;
using Microsoft.EntityFrameworkCore;

namespace AttendanceEngine.Services.Services;

public class AttendanceService (IUnitOfWork unitOfWork) : IAttendanceService
{
    public async Task<(bool Status, string Message, bool wasPresent)> hasAttended(string username, Guid sessionId)
    {
        var session = await unitOfWork.Sessions.Table
            .Include(s => s.Classroom)
            .Where(s => s.Id == sessionId)
            .FirstOrDefaultAsync();
        if (session == null) return (false, "Session not found", false);
        
        var classroom = session.Classroom;

        var wasPresent = await unitOfWork.Detections.Table
            .Include(d => d.Student)
            .Include(d => d.Classroom)
            .Where(d =>
                d.Classroom.Id == classroom.Id
                && d.Student.Username == username
                && d.DetectedAt >= session.StartTime
                && d.DetectedAt <= session.EndTime
            ).AnyAsync();

        var wasIdentified = await unitOfWork.Identifications.Table
            .Include(i => i.Student)
            .Where(i =>
                i.Student.Username == username
                && i.IdentifiedAt >= session.StartTime
                && i.IdentifiedAt <= session.EndTime
            ).AnyAsync();

        return (true, "Attendance calculated", wasIdentified && wasPresent);
    }
}