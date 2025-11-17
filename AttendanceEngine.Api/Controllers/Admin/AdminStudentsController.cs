using AttendanceEngine.Api.Controllers.Admin.Common;
using AttendanceEngine.Services.Dtos.Student;
using AttendanceEngine.Services.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceEngine.Api.Controllers.Admin;

[Route("api/admin/students")]
public class AdminStudentsController(IStudentService service)
    : AdminCrudController<string, StudentCreateDto, StudentUpdateDto, StudentReadDto>(service);