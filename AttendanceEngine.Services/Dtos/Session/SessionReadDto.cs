namespace AttendanceEngine.Services.Dtos.Session;

public class SessionReadDto
{
    public Guid Id { get; init; }
    public required DateTime StartTime { get; init; }
    public required DateTime EndTime { get; init; }
    public required Guid ClassroomId { get; init; }
    public required Guid CourseId { get; init; }
    public Guid? RepeatingSessionId { get; init; }
    public required bool IsCancelled { get; init; }
    public Guid? CancellationId { get; init; }
}