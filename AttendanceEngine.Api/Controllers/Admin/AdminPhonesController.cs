using AttendanceEngine.Api.Controllers.Admin.Common;
using AttendanceEngine.Services.Dtos.Phone;
using AttendanceEngine.Services.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceEngine.Api.Controllers.Admin;

[Route("api/admin/phones")]
public class AdminPhonesController(IPhoneService service)
    : AdminCrudController<Guid, PhoneCreateDto, PhoneUpdateDto, PhoneReadDto>(service);