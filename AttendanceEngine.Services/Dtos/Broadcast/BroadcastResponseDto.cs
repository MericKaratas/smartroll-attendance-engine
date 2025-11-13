namespace AttendanceEngine.Services.Dtos.Broadcast;

public sealed record BroadcastResponseDto(
    string BroadcastKey, 
    long MillisToBroadcast
    );