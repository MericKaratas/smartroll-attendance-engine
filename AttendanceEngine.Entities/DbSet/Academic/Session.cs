using System.ComponentModel.DataAnnotations;

namespace AttendanceEngine.Entities.DbSet.Academic;

public class Session
{
    [Key]
    public required Guid Id { get; set; }
    
    public required DateTime StartTime { get; set; }
    
    public required DateTime EndTime { get; set; }
    
    public required Classroom Classroom { get; set; }
    
    public required Course Course { get; set; }
    
    public Cancellation? Cancellation { get; set; }
    
    public RepeatingSession? RepeatingSession { get; set; }
    
    public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
}