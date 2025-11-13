namespace AttendanceEngine.Services.Dtos.Classroom;

public class ClassroomReadDto
{
    public Guid Id { get; init; }
    public required string Name { get; init; }
    public string? Location { get; init; }
}