namespace AttendanceEngine.Services.Dtos.Broadcast;

public sealed record BroadcastValidateDto(
    DetectedBroadcast[] Broadcasts
    );