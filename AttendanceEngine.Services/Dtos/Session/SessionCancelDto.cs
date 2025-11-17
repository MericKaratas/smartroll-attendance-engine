namespace AttendanceEngine.Services.Dtos.Session;

public class SessionCancelDto
{
    public required string UserId { get; init; }
    public required string Reason { get; init; }
}