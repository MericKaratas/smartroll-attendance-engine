using AttendanceEngine.Services.Dtos.Session;
using AttendanceEngine.Services.Services.Common;

namespace AttendanceEngine.Services.Services.Interfaces;

public interface ISessionService : ICrudService<Guid, SessionCreateDto, SessionUpdateDto, SessionReadDto>
{
    Task<ServiceResult<bool>> CancelSessionAsync(Guid sessionId, SessionCancelDto dto);
    Task<ServiceResult<bool>> ReactivateSessionAsync(Guid sessionId);
    Task<ServiceResult<SessionReadDto>> GetNextSessionForStudentAsync(string studentUsername);
}