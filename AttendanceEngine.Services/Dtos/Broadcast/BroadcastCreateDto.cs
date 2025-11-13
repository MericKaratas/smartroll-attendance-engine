namespace AttendanceEngine.Services.Dtos.Broadcast;

public sealed record BroadcastCreateDto (
    string Key,
    string MacAddress
    );