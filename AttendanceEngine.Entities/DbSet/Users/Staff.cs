using System.ComponentModel.DataAnnotations;

namespace AttendanceEngine.Entities.DbSet.Users;

public class Staff : User
{
    [MaxLength(128)]
    public string? Title { get; set; }
    
    [MaxLength(128)]
    public string? Role { get; set; }
    
    [MaxLength(256)]
    public string? Office { get; set; }

    public bool IsAdmin { get; set; } = false;
    
    public ICollection<Student> AdvisedStudents { get; set; } = new List<Student>();
    
}