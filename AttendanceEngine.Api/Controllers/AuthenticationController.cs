using AttendanceEngine.Api.Controllers.Common;
using AttendanceEngine.Services.Dtos.Authentication;
using AttendanceEngine.Services.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceEngine.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthenticationController(IAuthenticationService authenticationService) : ControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] AuthenticationRequestDto request)
    {
        var result = await authenticationService.AuthenticateAsync(request);
        return this.ToActionResult(result);
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegistrationRequestDto request)
    {
        var result = await authenticationService.RegisterAsync(request);
        return this.ToActionResult(result);
    }
    
}