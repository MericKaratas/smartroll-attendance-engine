using AttendanceEngine.Services.Dtos.Course;
using AttendanceEngine.Services.Services.Common;

namespace AttendanceEngine.Services.Services.Interfaces;

public interface ICourseService : ICrudService<Guid, CourseCreateDto, CourseUpdateDto, CourseReadDto>
{
    Task<ServiceResult<bool>> AddStudentAsync(Guid courseId, string studentUsername);
    Task<ServiceResult<bool>> RemoveStudentAsync(Guid courseId, string studentUsername);
    Task<ServiceResult<bool>> AddTeacherAsync(Guid courseId, string staffUsername);
    Task<ServiceResult<bool>> RemoveTeacherAsync(Guid courseId, string staffUsername);
}