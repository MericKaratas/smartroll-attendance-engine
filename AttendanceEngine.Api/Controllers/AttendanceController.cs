using AttendanceEngine.Api.Controllers.Common;
using AttendanceEngine.Services.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceEngine.Api.Controllers;

[ApiController]
[Route("api/attendance")]
[Authorize]
public class AttendanceController(IAttendanceService attendanceService) : ControllerBase
{
    
    [HttpGet("current")]
    public async Task<IActionResult> CheckCurrentAttendance()
    {
        var username = User.Identity?.Name;
        if (string.IsNullOrWhiteSpace(username))
        {
            return Unauthorized(new { error = "User identity is missing." });
        }

        var result = await attendanceService.CheckCurrent(username);
        return this.ToActionResult(result);
    }
    [HttpGet("{sessionId:guid}")]
    public async Task<IActionResult> HasAttended(Guid sessionId)
    {
        var username = User.Identity?.Name;
        if (string.IsNullOrWhiteSpace(username))
        {
            return Unauthorized(new { error = "User identity is missing." });
        }

        var result = await attendanceService.HasAttended(username, sessionId);
        return this.ToActionResult(result);
    }
}