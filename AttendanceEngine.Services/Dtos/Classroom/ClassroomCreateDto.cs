namespace AttendanceEngine.Services.Dtos.Classroom;

public class ClassroomCreateDto
{
    public required string Name { get; init; }
    public string? Location { get; init; }
}