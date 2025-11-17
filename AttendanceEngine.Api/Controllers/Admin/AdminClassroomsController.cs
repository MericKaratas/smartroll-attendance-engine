using AttendanceEngine.Api.Controllers.Admin.Common;
using AttendanceEngine.Services.Dtos.Classroom;
using AttendanceEngine.Services.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceEngine.Api.Controllers.Admin;

[Route("api/admin/classrooms/")]
public class AdminClassroomsController(IClassroomService service) 
    : AdminCrudController<Guid, ClassroomCreateDto, ClassroomUpdateDto, ClassroomReadDto>(service);