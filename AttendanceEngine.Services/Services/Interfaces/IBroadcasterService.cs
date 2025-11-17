using AttendanceEngine.Services.Dtos.Phone;
using AttendanceEngine.Services.Services.Common;

namespace AttendanceEngine.Services.Services.Interfaces;

public interface IBroadcasterService
    : ICrudService<Guid, BroadcasterCreateDto, BroadcasterUpdateDto, BroadcasterReadDto>;