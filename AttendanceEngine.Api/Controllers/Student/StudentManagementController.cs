using AttendanceEngine.Entities.Dtos.Requests.Student;
using AttendanceEngine.Entities.Dtos.Response.Common;
using AttendanceEngine.Services.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceEngine.Api.Controllers.Student;

[Route("api/student/")]
[ApiController]
[Authorize(Roles = "Admin")]
public class StudentManagementController(IStudentService studentService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateStudent([FromBody] CreateStudentRequest request)
    {
        var result = await studentService.CreateStudent
        (
            request.Username,
            request.Name,
            request.StudentNumber,
            request.Department,
            request.AdvisorUsername
        );

        if (result.Success)
            return Ok( new MessageResponse { Message = result.Message });

        return BadRequest(result.Message);
    }
    
    [HttpDelete("{username}")]
    public async Task<IActionResult> DeleteStudent(string username)
    {
        var result = await studentService.DeleteStudent(username);

        if (result.Success)
            return Ok(new MessageResponse { Message = result.Message });
        
        return BadRequest(result.Message);
    }
}