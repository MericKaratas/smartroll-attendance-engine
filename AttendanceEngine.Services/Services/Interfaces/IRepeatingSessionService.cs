using AttendanceEngine.Services.Dtos.RepeatingSession;
using AttendanceEngine.Services.Services.Common;

namespace AttendanceEngine.Services.Services.Interfaces;

public interface IRepeatingSessionService : ICrudService<Guid, RepeatingSessionCreateDto, RepeatingSessionUpdateDto, RepeatingSessionReadDto>;