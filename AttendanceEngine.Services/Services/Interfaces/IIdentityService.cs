using AttendanceEngine.Services.Services.Common;
using Microsoft.AspNetCore.Http;

namespace AttendanceEngine.Services.Services.Interfaces;

public interface IIdentityService
{
    Task<ServiceResult<string>> ConfirmIdentity(string username, IFormFile file);
    Task<ServiceResult<string>> CreateIdentity(string username, IFormFile file);
}