using AttendanceEngine.Api.Controllers.Admin.Common;
using AttendanceEngine.Services.Dtos.Staff;
using AttendanceEngine.Services.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceEngine.Api.Controllers.Admin;

[Route("api/admin/staff")]
public class AdminStaffController(IStaffService service)
    : AdminCrudController<string, StaffCreateDto, StaffUpdateDto, StaffReadDto>(service);