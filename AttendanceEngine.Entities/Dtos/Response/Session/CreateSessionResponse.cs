namespace AttendanceEngine.Entities.Dtos.Response.Session;

public class CreateSessionResponse
{
    public Guid SessionId { get; set; }
    public string Message { get; set; } = string.Empty;
}