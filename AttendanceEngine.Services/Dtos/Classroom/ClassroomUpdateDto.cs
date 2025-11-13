namespace AttendanceEngine.Services.Dtos.Classroom;

public class ClassroomUpdateDto
{
    public required string Name { get; init; }
    public string? Location { get; init; }
}