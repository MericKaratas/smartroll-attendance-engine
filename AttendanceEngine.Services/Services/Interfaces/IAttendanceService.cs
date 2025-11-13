using AttendanceEngine.Services.Services.Common;

namespace AttendanceEngine.Services.Services.Interfaces;

public interface IAttendanceService
{

    Task<ServiceResult<bool>> CheckCurrent(string username);
    Task<ServiceResult<bool>> HasAttended(string username, Guid sessionId);
}