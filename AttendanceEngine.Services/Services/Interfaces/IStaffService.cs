namespace AttendanceEngine.Services.Services.Interfaces;

public interface IStaffService
{
    Task<(bool Success, string Message)> CreateStaff(string username, string name, bool admin);
    
    Task<(bool Success, string Message)> DeleteStaff(string username);
}