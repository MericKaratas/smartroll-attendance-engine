namespace AttendanceEngine.Services.Dtos.Session;

public class SessionUpdateDto
{
    public required DateTime StartTime { get; init; }
    public required DateTime EndTime { get; init; }
    public required Guid ClassroomId { get; init; }
    public required Guid CourseId { get; init; }
    public Guid? RepeatingSessionId { get; init; }
}