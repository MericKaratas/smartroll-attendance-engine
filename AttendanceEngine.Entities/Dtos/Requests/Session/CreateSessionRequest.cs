
namespace AttendanceEngine.Entities.Dtos.Requests.Session;

public class CreateSessionRequest
{
    public Guid ClassroomId { get; set; }
    public Guid CourseId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
}