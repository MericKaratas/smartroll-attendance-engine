namespace AttendanceEngine.Services.Services.Interfaces;

public interface ISessionService
{
    Task <(bool Status, string Message, Guid? SessionId)> CreateSession(Guid classroomId, Guid courseId, DateTime startTime, DateTime endTime);
   
    Task <(bool Status, string Message)> CancelSession(Guid sessionId, string reason);

    Task<(bool Status, string Message, ICollection<Guid>? sessions )> GetAll(string username);
    
    Task<(bool Status, string Message, Guid? sessionId)> GetNext(string username);
}