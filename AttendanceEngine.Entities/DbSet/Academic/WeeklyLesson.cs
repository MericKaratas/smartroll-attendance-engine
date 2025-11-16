using System.ComponentModel.DataAnnotations;
using AttendanceEngine.Entities.DbSet.Schedule;

namespace AttendanceEngine.Entities.DbSet.Academic;

public class WeeklyLesson
{
    [Key]
    public Guid Id { get; set; }
    
    public required DateTime StartDate { get; set; }
    
    public required DateTime EndDate { get; set; }
    
    public required DayOfWeek DayOfWeek { get; set; }
    
    public required TimeOnly StartTime { get; set; }
    
    public required TimeOnly EndTime { get; set; }
    
    public required Course Course { get; set; }
    
    public ICollection<Session> Sessions { get; set; } = new List<Session>();
}