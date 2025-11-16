using AttendanceEngine.Entities.Dtos.Response;
using AttendanceEngine.Services.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceEngine.Api.Controllers.Course;

[ApiController]
[Route("api/course/")]
[Authorize(Roles = "Admin")]
public class CourseController(ICourseService courseService) : ControllerBase
{
    
    [HttpGet("{courseId:guid}")]
    public async Task<IActionResult> GetCourse(Guid courseId)
    {
        var result = await courseService.GetCourse(courseId);
        
        if(result.Status) return Ok(new GetCourseResponse
        {
            Id = result.Course!.Id,
            Name = result.Course.Name,
            Code = result.Course.Code
        });
        
        return BadRequest(result.Message);
    }
    
    [HttpGet]
    public async Task<IActionResult> GetAllCourses()
    {
        var result = await courseService.GetCourses();

        if (result.Status) return Ok(result.Courses);
        
        return BadRequest(result.Message);
    }
}