namespace AttendanceEngine.Services.Dtos.Phone;

public record PhoneUpdateDto(
    string MacAddress,
    string Username
);