using System.ComponentModel.DataAnnotations;

namespace AttendanceEngine.Entities.DbSet.Users;

public class Student : User
{
    [MaxLength(16)]
    public required string StudentNumber { get; set; }
    
    [MaxLength(64)]
    public required string Department { get; set; }

    public int Year { get; set; } = 0;

    public int Semester { get; set; } = 0;
    
    public Identity.Identity? Identity { get; set; }
    public required Staff Advisor { get; set; }
}