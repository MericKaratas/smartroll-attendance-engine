using System.ComponentModel.DataAnnotations;
using AttendanceEngine.Entities.DbSet.Users;

namespace AttendanceEngine.Entities.DbSet.Academic;

public class Course
{
    [Key] 
    public Guid Id { get; set; }

    [MaxLength(128)] 
    public required string Name { get; set; }

    [MaxLength(16)] 
    public required string Code { get; set; }
    
    public ICollection<Student> Students { get; set; } = [];
    
}