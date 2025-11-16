using System.ComponentModel.DataAnnotations;
using AttendanceEngine.Entities.DbSet.Schedule;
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
    
    public ICollection<Staff> Teachers { get; set; } = new List<Staff>();
    
    public ICollection<WeeklyLesson> WeeklyLessons { get; set; } = new List<WeeklyLesson>();
    
    public ICollection<Student> Students { get; set; } = new List<Student>();
    
    public ICollection<Session> Sessions { get; set; } = new List<Session>();
}