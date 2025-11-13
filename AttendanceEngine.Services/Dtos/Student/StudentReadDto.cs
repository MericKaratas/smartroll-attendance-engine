namespace AttendanceEngine.Services.Dtos.Student;

public sealed record StudentReadDto(
    string Username,
    string Name,
    string Department,
    int Year,
    int Semester,
    string AdvisorUsername
);