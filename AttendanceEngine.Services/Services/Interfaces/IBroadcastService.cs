using AttendanceEngine.Services.Dtos.Broadcast;
using AttendanceEngine.Services.Services.Common;

namespace AttendanceEngine.Services.Services.Interfaces;

public interface IBroadcastService
{
    Task<ServiceResult<BroadcastResponseDto>> generateBroadcast(BroadcastCreateDto dto);

    Task<ServiceResult<bool>> validateBroadcasts(string username, BroadcastValidateDto dto);
}