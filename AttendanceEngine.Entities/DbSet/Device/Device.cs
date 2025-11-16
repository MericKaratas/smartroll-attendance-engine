using System.ComponentModel.DataAnnotations;
using AttendanceEngine.Entities.DbSet.Academic;

namespace AttendanceEngine.Entities.DbSet.Device;

public class Device
{
    [Key]
    public required Guid Id { get; set; }
    
    public Classroom? Classroom { get; set; }
    
    public required DateTime RegisteredAt { get; set; }
    
    public ICollection<Broadcast> Broadcasts { get; set; } = new List<Broadcast>();
}