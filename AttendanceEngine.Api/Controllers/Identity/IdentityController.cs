using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using AttendanceEngine.Entities.Dtos.Response.Common;
using AttendanceEngine.Services.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceEngine.Api.Controllers.Identity;

[ApiController]
[Route("api/identity/")]
[Authorize(Roles = "Student")]
public class IdentityController(IIdentityService identityService) : ControllerBase
{
    [HttpPost("identify")]
    public async Task<IActionResult> ConfirmIdentity(IFormFile image)
    {
        var allClaims = User.Claims.Select(c => $"{c.Type}: {c.Value}").ToList();
        
        var username = User.FindFirstValue(JwtRegisteredClaimNames.Name);
        
        if (string.IsNullOrEmpty(username)) return Unauthorized("User not authenticated.");

        var result = await identityService.ConfirmIdentity(username, image);

        if (result.Status)
            return Ok(new MessageResponse { Message = result.Message });
        
        return BadRequest(result.Message);
    }
    
    [HttpPost]
    public async Task<IActionResult> RegisterIdentity(IFormFile image)
    {
        var username = User.FindFirstValue(JwtRegisteredClaimNames.Name);
        
        Console.WriteLine(username);
        if (string.IsNullOrEmpty(username)) return Unauthorized("User not authenticated.");
        
        var result = await identityService.CreateIdentity(username, image);

        if (result.Status)
            return Ok(new MessageResponse { Message = result.Message });
        
        return BadRequest(result.Message);
    }
  

}