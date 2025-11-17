using AttendanceEngine.Services.Dtos.Authentication;
using AttendanceEngine.Services.Services.Common;

namespace AttendanceEngine.Services.Services.Interfaces;

public interface IAuthenticationService
{
    Task<ServiceResult<AuthenticationResultDto>> AuthenticateAsync(AuthenticationRequestDto request);

    Task<ServiceResult<RegistrationResultDto>> RegisterAsync(RegistrationRequestDto request);

    Task<bool> HasCredentials(string username);
}