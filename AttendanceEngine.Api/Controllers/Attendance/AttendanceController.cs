using AttendanceEngine.Services.Services;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceEngine.Api.Controllers.Attendance;

[ApiController]
[Route("api/attendance/")]
public class AttendanceController(IAttendanceService attendanceService) : ControllerBase
{
    [HttpGet("{username}/{sessionId:guid}")]
    public async Task<IActionResult> HasAttended(string username, Guid sessionId)
    {
        var result = await attendanceService.hasAttended(username, sessionId);

        if (result.Status)
            return Ok(new
            {
                result.Message,
                result.wasPresent
            });
        
        return BadRequest(result.Message);
    }
}