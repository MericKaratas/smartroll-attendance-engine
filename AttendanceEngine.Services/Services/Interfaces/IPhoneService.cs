using AttendanceEngine.Services.Dtos.Phone;
using AttendanceEngine.Services.Services.Common;

namespace AttendanceEngine.Services.Services.Interfaces;

public interface IPhoneService
    : ICrudService<Guid, PhoneCreateDto, PhoneUpdateDto, PhoneReadDto>;