namespace AttendanceEngine.Services.Services.Interfaces;

public interface IStudentService
{
    Task<(bool Success, string Message)> CreateStudent(string username, string name, string studentNumber, string department, string advisorUsername);
    
    Task<(bool Success, string Message)> DeleteStudent(string username);
}