namespace AttendanceEngine.Entities.Dtos.Requests.Student;

public class CreateStudentRequest
{
    public string Username { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string StudentNumber { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string AdvisorUsername { get; set; } = string.Empty;
}
