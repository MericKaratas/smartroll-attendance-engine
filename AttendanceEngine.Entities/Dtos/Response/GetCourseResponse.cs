namespace AttendanceEngine.Entities.Dtos.Response;

public class GetCourseResponse
{
    public required Guid Id { get; set; }
    public required string Name { get; set; } = string.Empty;
    public required string Code { get; set; } = string.Empty;
}