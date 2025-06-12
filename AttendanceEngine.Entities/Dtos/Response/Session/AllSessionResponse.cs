namespace AttendanceEngine.Entities.Dtos.Response.Session;

public class AllSessionResponse
{
    public Guid[] sessionIds { get; set; }
    public string Message { get; set; }
}