using AttendanceEngine.Api.Controllers.Admin.Common;
using AttendanceEngine.Services.Dtos.Phone;
using AttendanceEngine.Services.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceEngine.Api.Controllers.Admin;

[Route("api/admin/broadcasters")]
public class AdminBroadcastersController(IBroadcasterService service)
    : AdminCrudController<Guid, BroadcasterCreateDto, BroadcasterUpdateDto, BroadcasterReadDto>(service);