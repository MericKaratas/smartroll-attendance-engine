using AttendanceEngine.Entities.Dtos.Requests.Session;
using AttendanceEngine.Entities.Dtos.Response.Common;
using AttendanceEngine.Entities.Dtos.Response.Session;
using AttendanceEngine.Services.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceEngine.Api.Controllers.Session;

[ApiController]
[Route("api/session/")]
[Authorize(Roles = "Admin")]
public class SessionManagementController(ISessionService sessionService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateSession([FromBody] CreateSessionRequest request)
    {
        var result = await sessionService.CreateSession(
            request.ClassroomId,
            request.CourseId,
            request.StartDate,
            request.EndDate
        );

        if (result.Status)
            return Ok(new CreateSessionResponse { SessionId = result.SessionId!.Value, Message = result.Message });
        
        return BadRequest(result.Message);
    }

    [HttpPut("{sessionId:guid}/cancel")]
    public async Task<IActionResult> CancelSession(Guid sessionId, [FromBody] CancelSessionRequest request)
    {
        var result = await sessionService.CancelSession(sessionId, request.Reason);

        if (result.Status)
            return Ok(new MessageResponse { Message = result.Message });

        return BadRequest(result.Message);
    }   
}