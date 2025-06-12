namespace AttendanceEngine.Services.Services;

public interface IAttendanceService
{
    Task<(bool Status, string Message, bool wasPresent)> hasAttended(string username, Guid sessionId);
}