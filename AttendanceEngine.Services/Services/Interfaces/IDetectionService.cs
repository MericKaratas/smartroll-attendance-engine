

namespace AttendanceEngine.Services.Services.Interfaces;

public interface IDetectionService
{
    Task<(bool Status, string Message)> HandleDetection(string[] owners, Guid classroomId);
    
}