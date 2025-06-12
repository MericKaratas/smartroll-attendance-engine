namespace AttendanceEngine.Entities.Dtos.Requests.Staff;

public class CreateStaffRequest
{
    public string Username { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool IsAdmin { get; set; } = false;
}
