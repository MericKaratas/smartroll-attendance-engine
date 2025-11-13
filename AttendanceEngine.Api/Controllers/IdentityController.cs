using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using AttendanceEngine.Api.Controllers.Common;
using AttendanceEngine.Services.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceEngine.Api.Controllers;

[ApiController]
[Route("api/id/")]
[Authorize(Roles = "Student")]
public class IdentityController(IIdentityService identityService) : ControllerBase
{

    [HttpPost("identify")]
    public async Task<IActionResult> ConfirmIdentity(IFormFile image)
    {
        var username = User.FindFirstValue(JwtRegisteredClaimNames.Name);

        if (string.IsNullOrEmpty(username)) return Unauthorized("User not authenticated.");

        var result = await identityService.ConfirmIdentity(username, image);
        return this.ToActionResult(result);
    }

    [HttpPost]
    public async Task<IActionResult> RegisterIdentity(IFormFile image)
    {
        var username = User.FindFirstValue(JwtRegisteredClaimNames.Name);

        if (string.IsNullOrEmpty(username)) return Unauthorized("User not authenticated.");

        var result = await identityService.CreateIdentity(username, image);
        return this.ToActionResult(result);
    }
}