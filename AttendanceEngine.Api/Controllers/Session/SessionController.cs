using AttendanceEngine.Entities.Dtos.Response.Session;
using AttendanceEngine.Services.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceEngine.Api.Controllers.Session;

[ApiController]
[Route("api/session/")]
[Authorize(Roles = "Admin")]
public class SessionController(ISessionService sessionService) : ControllerBase
{
    [HttpGet("student/next/{studentUsername}")]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> GetNextForStudent(string studentUsername)
    {
        var result = await sessionService.GetNext(studentUsername);

        if (result.Status)
            return Ok(new NextSessionResponse { sessionId = result.sessionId!.Value, Message = result.Message });
        
        return BadRequest(result.Message);
    }
    
    [HttpGet("student/all/{studentUsername}")]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> GetFutureSessionsForStudent(string studentUsername)
    {
        var result = await sessionService.GetAll(studentUsername);
        
        if (result.Status)
            return Ok(new AllSessionResponse { sessionIds = result.sessions!.ToArray(), Message = result.Message });
        
        return BadRequest(result.Message);
    }

}