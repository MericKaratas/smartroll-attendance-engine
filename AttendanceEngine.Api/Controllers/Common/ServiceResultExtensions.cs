using AttendanceEngine.Services.Services.Common;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceEngine.Api.Controllers.Common;

public static class ServiceResultExtensions
{
    public static ActionResult ToActionResult<T>(
        this ControllerBase controller,
        ServiceResult<T> result)
    {
        var statusCode = (int)result.StatusCode;
        if (statusCode == StatusCodes.Status204NoContent) return controller.StatusCode(statusCode);
        return result.Success 
            ? controller.StatusCode(statusCode, result.Data) 
            : controller.StatusCode(statusCode, new { error = result.Error });
    }
}