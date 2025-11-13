namespace AttendanceEngine.Services.Dtos.Phone;


public record BroadcasterCreateDto(
    string MacAddress,
    Guid? ClassroomId
);