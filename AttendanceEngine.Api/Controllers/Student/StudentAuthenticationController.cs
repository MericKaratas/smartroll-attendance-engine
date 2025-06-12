using AttendanceEngine.Entities.Dtos.Requests.Authentication;
using AttendanceEngine.Entities.Dtos.Response.Authentication;
using AttendanceEngine.Entities.Dtos.Response.Common;
using AttendanceEngine.Services.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceEngine.Api.Controllers.Student;

[Route("api/student/auth/")]
[ApiController]
public class StudentAuthenticationController(IAuthenticationService authenticationService) : ControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var result = await authenticationService.AuthenticateAsync(request.Username, request.Password);
        
        if (result.Success) return Ok(new LoginResponse { Token = result.Token! });

        return Unauthorized(result.Message);
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var created = await authenticationService.HasCredentials(request.Username);

        if (created)
            return BadRequest("Already registered");
        
        var result = await authenticationService.RegisterAsync(request.Username, request.Password);

        if (result.Success)
            return Ok(new MessageResponse { Message = result.Message });
        
        return BadRequest(result.Message);
    }
}