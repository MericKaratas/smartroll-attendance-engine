using System.ComponentModel.DataAnnotations;
using AttendanceEngine.Entities.DbSet.Users;

namespace AttendanceEngine.Entities.DbSet.Device;

public class Broadcast
{
    [Key]
    public required Guid Id { get; set; }
    
    public required string Key { get; set; }
    
    public required DateTime Timestamp { get; set; }
    
    public required Device Device { get; set; }
}