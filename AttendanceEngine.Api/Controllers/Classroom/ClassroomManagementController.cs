using AttendanceEngine.Entities.Dtos.Requests.Course;
using AttendanceEngine.Entities.Dtos.Response.Common;
using AttendanceEngine.Services.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceEngine.Api.Controllers.Classroom;

[ApiController]
[Route("api/classroom/")]
[Authorize(Roles = "Admin")]
public class ClassroomManagementController(IClassroomService classroomService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateCourse([FromBody] CreateCourseRequest request)
    {
        var result = await classroomService.CreateClassroom(request.Name, request.Code);
        
        if(result.Status) return Ok(new MessageResponse { Message = result.Message});
        
        return BadRequest(result.Message);
    }
}