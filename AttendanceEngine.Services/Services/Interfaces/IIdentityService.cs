using Microsoft.AspNetCore.Http;

namespace AttendanceEngine.Services.Services.Interfaces;

public interface IIdentityService
{
    Task<(bool Status, string Message)> ConfirmIdentity(string username, IFormFile file);
    
    Task<(bool Status, string Message)> CreateIdentity(string username, IFormFile file);
}