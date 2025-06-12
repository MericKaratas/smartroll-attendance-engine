using System.ComponentModel.DataAnnotations;
using AttendanceEngine.Entities.DbSet.Users;

namespace AttendanceEngine.Entities.DbSet.Academic;

public class Course
{
    [Key] public Guid Id { get; set; }

    [MaxLength(128)] public string Name { get; set; } = string.Empty;

    [MaxLength(16)] public string Code { get; set; }
    
    public ICollection<Student> Students { get; set; } = [];
    
}