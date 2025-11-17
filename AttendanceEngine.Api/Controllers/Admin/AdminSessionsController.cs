using AttendanceEngine.Api.Controllers.Admin.Common;
using AttendanceEngine.Api.Controllers.Common;
using AttendanceEngine.Services.Dtos.Session;
using AttendanceEngine.Services.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceEngine.Api.Controllers.Admin;

[Route("api/admin/sessions")]
public class AdminSessionsController(
    ISessionService service
) : AdminCrudController<Guid, SessionCreateDto, SessionUpdateDto, SessionReadDto>(service)
{
    [HttpPost("{id:guid}/cancel")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<bool>> CancelSession(Guid id, [FromBody] SessionCancelDto dto)
    {
        var result = await service.CancelSessionAsync(id, dto);
        return this.ToActionResult(result);
    }

    [HttpPost("{id:guid}/reactivate")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<bool>> ReactivateSession(Guid id)
    {
        var result = await service.ReactivateSessionAsync(id);
        return this.ToActionResult(result);
    }
}