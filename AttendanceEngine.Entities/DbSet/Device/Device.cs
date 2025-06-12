using System.ComponentModel.DataAnnotations;
using AttendanceEngine.Entities.DbSet.Academic;

namespace AttendanceEngine.Entities.DbSet.Device;

public class Device
{
    [Key]
    public required Guid Marker { get; set; }
    
    public required Classroom Classroom { get; set; }
    
    public required DateTime RegisteredAt { get; set; }
}