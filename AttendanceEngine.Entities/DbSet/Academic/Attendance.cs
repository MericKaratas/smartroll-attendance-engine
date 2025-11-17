using System.ComponentModel.DataAnnotations;
using AttendanceEngine.Entities.DbSet.Device;
using AttendanceEngine.Entities.DbSet.Identity;
using AttendanceEngine.Entities.DbSet.Users;

namespace AttendanceEngine.Entities.DbSet.Academic;

public class Attendance
{
    [Key]
    public Guid Id { get; set; }
    
    public required Session Session { get; set; }
    
    public required Student Student { get; set; }
    
    public required Identification Identification { get; set; }
    
    public required Detection Detection { get; set; }
    
    public DateTime AttendanceTime { get; set; }
}