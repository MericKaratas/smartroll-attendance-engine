using System.ComponentModel.DataAnnotations;
using AttendanceEngine.Entities.DbSet.Academic;
using AttendanceEngine.Entities.DbSet.Users;

namespace AttendanceEngine.Entities.DbSet.Device;

public class Detection
{
    [Key]
    public Guid Id { get; set; }
    
    public required Student Student { get; set; }
    
    public required Classroom Classroom { get; set; }
    
    public required DateTime DetectedAt { get; set; } = DateTime.UtcNow;
}