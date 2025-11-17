using AttendanceEngine.Api.Controllers.Admin.Common;
using AttendanceEngine.Services.Dtos.RepeatingSession;
using AttendanceEngine.Services.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceEngine.Api.Controllers.Admin;

[Route("api/admin/repeating-sessions")]
public class AdminRepeatingSessionsController(IRepeatingSessionService service) 
    : AdminCrudController<Guid, RepeatingSessionCreateDto, RepeatingSessionUpdateDto, RepeatingSessionReadDto>(service);