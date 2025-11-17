using AttendanceEngine.Api.Controllers.Common;
using AttendanceEngine.Services.Services.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceEngine.Api.Controllers.Admin.Common;

[ApiController]
[Authorize(Roles = "Admin")]
public abstract class AdminCrudController<TKey, TCreateDto, TUpdateDto, TReadDto>(
    ICrudService<TKey, TCreateDto, TUpdateDto, TReadDto> service
) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<TReadDto>>> GetAll()
    {
        var result = await service.GetAllAsync();
        return this.ToActionResult(result);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TReadDto>> GetById([FromRoute] TKey id)
    {
        var result = await service.GetByIdAsync(id);
        return this.ToActionResult(result);
    }
    

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK)] 
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<TReadDto>> Create([FromBody] TCreateDto dto)
    {
        var result = await service.CreateAsync(dto);
        return this.ToActionResult(result);
    }
    

    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<bool>> Update([FromRoute] TKey id, [FromBody] TUpdateDto dto)
    {
        var result = await service.UpdateAsync(id, dto);
        return this.ToActionResult(result);
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<bool>> Delete([FromRoute] TKey id)
    {
        var result = await service.DeleteAsync(id);
        return this.ToActionResult(result);
    }
}