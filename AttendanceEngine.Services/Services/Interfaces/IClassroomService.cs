using AttendanceEngine.Services.Dtos.Classroom;
using AttendanceEngine.Services.Services.Common;

namespace AttendanceEngine.Services.Services.Interfaces;

public interface IClassroomService : ICrudService<Guid, ClassroomCreateDto, ClassroomUpdateDto, ClassroomReadDto>;