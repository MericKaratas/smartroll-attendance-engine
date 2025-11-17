using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using AttendanceEngine.Api.Controllers.Common;
using AttendanceEngine.Services.Dtos.Broadcast;
using AttendanceEngine.Services.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceEngine.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BroadcastController : ControllerBase
{
    private readonly IBroadcastService _broadcastService;

    public BroadcastController(IBroadcastService broadcastService)
    {
        _broadcastService = broadcastService ?? throw new ArgumentNullException(nameof(broadcastService));
    }

    [HttpPost]
    public async Task<ActionResult> GenerateBroadcast([FromBody] BroadcastCreateDto dto)
    {
        var result = await _broadcastService.generateBroadcast(dto);
        return this.ToActionResult(result);
    }

    [HttpPost("validate")]
    public async Task<ActionResult> ValidateBroadcasts([FromBody] BroadcastValidateDto dto)
    {
        var username = User.FindFirstValue(JwtRegisteredClaimNames.Name);
        if (string.IsNullOrWhiteSpace(username))
        {
            return Unauthorized("Unable to determine user from token.");
        }

        var result = await _broadcastService.validateBroadcasts(username, dto);
        return this.ToActionResult(result);
    }
}