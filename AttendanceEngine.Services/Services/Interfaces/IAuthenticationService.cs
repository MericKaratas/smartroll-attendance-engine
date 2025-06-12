namespace AttendanceEngine.Services.Services.Interfaces;

public interface IAuthenticationService
{
    Task<(bool Success, string Message, string? Token)> AuthenticateAsync(string username, string password);

    Task<(bool Success, string Message)> RegisterAsync(string username, string password);

    Task<bool> HasCredentials(string username);
    
}