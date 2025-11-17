using System.ComponentModel.DataAnnotations;
using AttendanceEngine.Entities.DbSet.Academic;

namespace AttendanceEngine.Entities.DbSet.Users;

public class Student : User
{
    [MaxLength(64)]
    public required string Department { get; set; }

    public int Year { get; set; } = 0;

    public int Semester { get; set; } = 0;
    
    public Identity.Identity? Identity { get; set; }
    
    public required Staff Advisor { get; set; }
    
    public ICollection<Course> Courses { get; set; } = new List<Course>();
}