using AttendanceEngine.Api.Controllers.Admin.Common;
using AttendanceEngine.Api.Controllers.Common;
using AttendanceEngine.Services.Dtos.Course;
using AttendanceEngine.Services.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceEngine.Api.Controllers.Admin;

[Route("api/admin/courses")]
public class AdminCoursesController(
    ICourseService service
) : AdminCrudController<Guid, CourseCreateDto, CourseUpdateDto, CourseReadDto>(service)
{
    [HttpPost("{id:guid}/students/{studentUsername}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<bool>> AddStudent(Guid id, string studentUsername)
    {
        var result = await service.AddStudentAsync(id, studentUsername);
        return this.ToActionResult(result);
    }

    [HttpDelete("{id:guid}/students/{studentUsername}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<bool>> RemoveStudent(Guid id, string studentUsername)
    {
        var result = await service.RemoveStudentAsync(id, studentUsername);
        return this.ToActionResult(result);
    }

    [HttpPost("{id:guid}/teachers/{staffUsername}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<bool>> AddTeacher(Guid id, string staffUsername)
    {
        var result = await service.AddTeacherAsync(id, staffUsername);
        return this.ToActionResult(result);
    }

    [HttpDelete("{id:guid}/teachers/{staffUsername}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<bool>> RemoveTeacher(Guid id, string staffUsername)
    {
        var result = await service.RemoveTeacherAsync(id, staffUsername);
        return this.ToActionResult(result);
    }
}