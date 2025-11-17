namespace AttendanceEngine.Services.Dtos.Phone;

public record BroadcasterUpdateDto(
    string MacAddress,
    Guid? ClassroomId
);
