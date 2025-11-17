using AttendanceEngine.Entities.DbSet.Academic;

namespace AttendanceEngine.Entities.DbSet.Device;

public class Broadcaster : Device
{
    public Classroom? Classroom { get; set; }
    
    public ICollection<Broadcast> Broadcasts { get; set; } = new List<Broadcast>();
}