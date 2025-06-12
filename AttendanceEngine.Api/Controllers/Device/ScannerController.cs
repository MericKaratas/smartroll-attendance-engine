using AttendanceEngine.Entities.Dtos.Requests.Device;
using AttendanceEngine.Entities.Dtos.Response.Common;
using AttendanceEngine.Services.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceEngine.Api.Controllers.Device;

[ApiController]
[Route("api/device")]
[Authorize(Roles = "Admin")]
public class ScannerController(IDeviceService deviceService, IDetectionService detectionService) : ControllerBase
{
    [HttpPost("detect")]
    public async Task<IActionResult> ReportDetection([FromBody] ReportDetectionRequest request)
    {
        var classroomResult = await deviceService.GetScannerClassroom(request.ScannerMarker);

        if (!classroomResult.Status)
            return BadRequest(classroomResult.Message);

        if (classroomResult.classroomId == null)
            return BadRequest("Classroom ID is missing");
        
        var classroomId = classroomResult.classroomId.Value;

        var foundOwners = request.FoundMarkers    
            .Select(deviceService.GetOwner)
            .Where(owner => owner != null)
            .Select(g => g!)
            .ToArray();

        var result = await detectionService.HandleDetection(foundOwners, classroomId);
        
        if (result.Status)
            return Ok(new MessageResponse { Message = result.Message });

        return BadRequest(result.Message);
    }
    
    [HttpPost("register")]
    public async Task<IActionResult> RegisterScanner([FromBody] ScannerDeviceRegisterRequest request)
    {
        var result = await deviceService.RegisterScanner(request.Marker, request.ClassroomId);

        if (result.Status)
            return Ok(new MessageResponse { Message = result.Message });

        return BadRequest(result.Message);
    }
    
    [HttpDelete("remove")]
    public async Task<IActionResult> RemoveScanner([FromQuery] Guid marker)
    {
        var result = await deviceService.RemoveScanner(marker);

        if (result.Status)
            return Ok(new MessageResponse { Message = result.Message });

        return BadRequest(result.Message);
    }
}