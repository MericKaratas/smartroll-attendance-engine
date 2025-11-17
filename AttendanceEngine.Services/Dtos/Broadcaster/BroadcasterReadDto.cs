namespace AttendanceEngine.Services.Dtos.Phone;

public record BroadcasterReadDto(
    Guid Id,
    string MacAddress,
    Guid? ClassroomId,
    DateTime RegisteredAtUtc
);