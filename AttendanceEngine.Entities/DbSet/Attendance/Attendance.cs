using System.ComponentModel.DataAnnotations;
using AttendanceEngine.Entities.DbSet.Schedule;
using AttendanceEngine.Entities.DbSet.Users;

namespace AttendanceEngine.Entities.DbSet.Attendance;

public class Attendance
{
    [Key]
    public Guid Id { get; set; }
    
    public required Session Session { get; set; }
    
    public required Student Student { get; set; }
    
    public required bool IsPresent { get; set; }
    
    public required bool IsPerson { get; set; }
    
    public DateTime AttendanceTime { get; set; }
}