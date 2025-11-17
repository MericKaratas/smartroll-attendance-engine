namespace AttendanceEngine.Services.Dtos.Course;

public class CourseReadDto
{
    public required Guid Id { get; set; }
    
    public required string Name { get; set; }
    
    public required string Code { get; set; }
    
    public ICollection<Guid> RepeatingSessionIds { get; set; } = [];
}