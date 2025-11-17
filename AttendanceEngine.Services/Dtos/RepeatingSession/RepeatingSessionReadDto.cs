namespace AttendanceEngine.Services.Dtos.RepeatingSession;

public class RepeatingSessionReadDto
{
    public required Guid Id { get; init; }
    public required DateTime StartDate { get; init; }
    public required DateTime EndDate { get; init; }
    public required DayOfWeek DayOfWeek { get; init; }
    public required TimeOnly StartTime { get; init; }
    public required TimeOnly EndTime { get; init; }
    public required Guid CourseId { get; init; }
    public required Guid ClassroomId { get; init; }
}