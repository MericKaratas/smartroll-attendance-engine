using AttendanceEngine.DataService.Data;
using AttendanceEngine.Services.Services.Common;
using AttendanceEngine.Services.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AttendanceEngine.Services.Services;

public class AttendanceService (IUnitOfWork unitOfWork) : IAttendanceService
{
    public async Task<ServiceResult<bool>> HasAttended(string username, Guid sessionId)
    {
        var session = await unitOfWork.Sessions.Table
            .Include(s => s.Classroom)
            .FirstOrDefaultAsync(s => s.Id == sessionId);

        if (session == null)
        {
            return ServiceResult<bool>.NotFound("Session not found.");
        }

        var cachedAttendance = await unitOfWork.Attendances.Table
            .Include(a => a.Student)
            .FirstOrDefaultAsync(a =>
                a.Session.Id == sessionId &&
                a.Student.Username == username);

        if (cachedAttendance is not null) return ServiceResult<bool>.Ok(true);
        

        var wasPresent = await unitOfWork.Detections.Table
            .Include(d => d.Student)
            .Include(d => d.Classroom)
            .AnyAsync(d =>
                d.Classroom.Id == session.Classroom.Id
                && d.Student.Username == username
                && d.DetectedAt >= session.StartTime
                && d.DetectedAt <= session.EndTime);

        var wasIdentified = await unitOfWork.Identifications.Table
            .Include(i => i.Student)
            .AnyAsync(i =>
                i.Student.Username == username
                && i.IdentifiedAt >= session.StartTime
                && i.IdentifiedAt <= session.EndTime);

        var attended = wasPresent && wasIdentified;
        return attended
            ? ServiceResult<bool>.Ok(true)
            : ServiceResult<bool>.NoContent();
    }

    public async Task<ServiceResult<bool>> CheckCurrent(string username)
    {
        var now = DateTime.UtcNow;

        var currentSession = await unitOfWork.Sessions.Table
            .Include(s => s.Classroom)
            .Where(s =>
                s.Cancellation == null &&
                s.StartTime <= now &&
                s.EndTime >= now)
            .OrderByDescending(s => s.StartTime)
            .FirstOrDefaultAsync();
        
        if (currentSession == null) return ServiceResult<bool>.NotFound("No active session found.");

        return await HasAttended(username, currentSession.Id);
    }
    
}