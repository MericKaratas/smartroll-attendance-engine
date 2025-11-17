namespace AttendanceEngine.Services.Dtos.Phone;

public record PhoneReadDto(
    Guid Id,
    string MacAddress,
    string Username,
    DateTime RegisteredAtUtc
);