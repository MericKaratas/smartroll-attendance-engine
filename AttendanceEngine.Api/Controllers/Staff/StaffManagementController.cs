using AttendanceEngine.Entities.Dtos.Requests.Staff;
using AttendanceEngine.Entities.Dtos.Response.Common;
using AttendanceEngine.Services.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceEngine.Api.Controllers.Staff;

[Route("api/staff/")]
[ApiController]
public class StaffManagementController(IStaffService staffService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateStudent([FromBody] CreateStaffRequest request)
    {
        var result = await staffService.CreateStaff
        (
            request.Username,
            request.Name,
            request.IsAdmin
        );

        if (result.Success)
            return Ok( new MessageResponse { Message = result.Message });

        return BadRequest(result.Message);
    }
    
    [HttpDelete("{username}")]
    public async Task<IActionResult> DeleteStudent(string username)
    {
        var result = await staffService.DeleteStaff(username);

        if (result.Success)
            return Ok(new MessageResponse { Message = result.Message });
        
        return BadRequest(result.Message);
    }
}