using AttendanceEngine.Services.Dtos.Student;
using AttendanceEngine.Services.Services.Common;

namespace AttendanceEngine.Services.Services.Interfaces;

public interface IStudentService : ICrudService<string, StudentCreateDto, StudentUpdateDto, StudentReadDto>;