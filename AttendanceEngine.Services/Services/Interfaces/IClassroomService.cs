namespace AttendanceEngine.Services.Services.Interfaces;

public interface IClassroomService
{
    Task<(bool Status, string Message)> CreateClassroom(string name, string? location);
}