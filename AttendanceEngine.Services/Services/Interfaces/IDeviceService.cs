
namespace AttendanceEngine.Services.Services.Interfaces;

public interface IDeviceService
{    
    DateTime RegisterMobile(string username, Guid marker);
    
    bool IsDetected(Guid marker);

    string? GetOwner(Guid marker);

    Task<(bool Status, string Message)> RegisterScanner(Guid marker, Guid classroomId);

    Task<(bool Status, string Message, Guid? classroomId)> GetScannerClassroom(Guid marker); 

    Task<(bool Status, string Message)> RemoveScanner(Guid marker);
}