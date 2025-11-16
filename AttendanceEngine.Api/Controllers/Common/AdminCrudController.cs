using AttendanceEngine.Services.Services.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceEngine.Api.Controllers.Common;

[ApiController]
[Authorize(Roles = "Admin")]
public class AdminCrudController<TKey, TEntity>(ICrudService<TKey, TEntity> service) : ControllerBase
    where TEntity : class
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var items = await service.GetAllAsync();
        return Ok(items);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute] TKey id)
    {
        var item = await service.GetByIdAsync(id);
        if (item is null) return NotFound();
        return Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] TEntity entity)
    {
        var success = await service.CreateAsync(entity);
        if (!success) return BadRequest("Could not create entity.");
        return Ok(entity);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update([FromRoute] TKey id, [FromBody] TEntity entity)
    {
        var success = await service.UpdateAsync(id, entity);
        if (!success) return NotFound();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] TKey id)
    {
        var success = await service.DeleteAsync(id);
        if (!success) return NotFound();
        return NoContent();
    }
}