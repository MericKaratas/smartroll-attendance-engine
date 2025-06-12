using System.Security.Claims;
using AttendanceEngine.Entities.Dtos.Requests.Device;
using AttendanceEngine.Entities.Dtos.Response.Device;
using AttendanceEngine.Services.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;

namespace AttendanceEngine.Api.Controllers.Device;

[ApiController]
[Route("api/device")]
[Authorize]
public class MobileController(IDeviceService deviceService) : ControllerBase
{
    [HttpPost("bind")]
    public async Task<IActionResult> RegisterDevice([FromBody] MobileDeviceRegisterRequest request)
    {
        var username = User.FindFirstValue(JwtRegisteredClaimNames.Sub);
        if (string.IsNullOrEmpty(username))
        {
            return Unauthorized("User not authenticated.");
        }
        
        var validUntil = deviceService.RegisterMobile(username, request.Marker);

        return Ok(new DeviceRegisterResponse
        {
            Message = "Device registered successfully",
            Marker = request.Marker,
            ValidUntil = validUntil
        });
    }
    
    [HttpGet("is-bound")]
    public async Task<IActionResult> IsDetected([FromQuery] Guid marker)
    {
        var username = User.FindFirstValue(JwtRegisteredClaimNames.Sub);
        if (string.IsNullOrEmpty(username))
        {
            return Unauthorized("User not authenticated.");
        }

        var isRegistered = deviceService.IsDetected(marker);
        
        return Ok(new
        {
            isRegistered
        });
    }
    
}