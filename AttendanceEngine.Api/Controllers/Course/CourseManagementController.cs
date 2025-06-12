using AttendanceEngine.Entities.Dtos.Requests.Course;
using AttendanceEngine.Entities.Dtos.Response.Common;
using AttendanceEngine.Services.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceEngine.Api.Controllers.Course;

[ApiController]
[Route("api/course/")]
[Authorize(Roles = "Admin")]
public class CourseManagementController(ICourseService courseService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateCourse([FromBody] CreateCourseRequest request)
    {
        var result = await courseService.CreateCourse(request.Name, request.Code);
        
        if(result.Status) return Ok(new MessageResponse { Message = result.Message});
        
        return BadRequest(result.Message);
    }

    [HttpDelete("{courseId:guid}")]
    public async Task<IActionResult> DeleteCourse(Guid courseId)
    {
        var result = await courseService.DeleteCourse(courseId);
        
        if(result.Status) return Ok(new MessageResponse { Message = result.Message});
        
        return BadRequest(result.Message);
    }
    
    [HttpPost("{courseId:guid}/students")]
    public async Task<IActionResult> AddStudent(Guid courseId, [FromBody] AddStudentRequest request)
    {
        var result = await courseService.AddStudent(courseId, request.username);
        
        if(result.Status) return Ok(new MessageResponse { Message = result.Message});
        
        return BadRequest(result.Message);
    }
    
}