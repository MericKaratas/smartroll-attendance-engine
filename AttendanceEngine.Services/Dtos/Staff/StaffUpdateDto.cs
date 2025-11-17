namespace AttendanceEngine.Services.Dtos.Staff;

public sealed record StaffUpdateDto(
    string Name,
    string? Title,
    string? Role,
    string? Office,
    bool IsAdmin
);
