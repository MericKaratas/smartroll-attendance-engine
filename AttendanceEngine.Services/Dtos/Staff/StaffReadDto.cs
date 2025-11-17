namespace AttendanceEngine.Services.Dtos.Staff;

public sealed record StaffReadDto(
    string Username,
    string Name,
    string? Title,
    string? Role,
    string? Office,
    bool IsAdmin
);