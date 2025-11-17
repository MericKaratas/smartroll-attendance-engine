using AttendanceEngine.Services.Dtos.Staff;
using AttendanceEngine.Services.Services.Common;

namespace AttendanceEngine.Services.Services.Interfaces;

public interface IStaffService : ICrudService<string, StaffCreateDto, StaffUpdateDto, StaffReadDto>;