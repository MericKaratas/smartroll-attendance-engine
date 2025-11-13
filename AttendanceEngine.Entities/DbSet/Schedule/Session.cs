using System.ComponentModel.DataAnnotations;
using AttendanceEngine.Entities.DbSet.Academic;

namespace AttendanceEngine.Entities.DbSet.Schedule;

public class Session
{
    [Key]
    public required Guid Id { get; set; }
    
    public required DateTime StartTime { get; set; }
    
    public required DateTime EndTime { get; set; }
    
    public required Classroom Classroom { get; set; }
    
    public required Course Course { get; set; }
    
    public required bool IsCancelled { get; set; }
    
    public string? CancelReason { get; set; }
    
    public WeeklyLesson? WeeklyLesson { get; set; }
    
    public ICollection<Attendance.Attendance> Attendances { get; set; } = new List<Attendance.Attendance>();
}