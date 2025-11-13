namespace AttendanceEngine.Services.Dtos.Broadcast;

public sealed record DetectedBroadcast(string Key, string MacAddress, DateTime TimeStamp, float Strength);