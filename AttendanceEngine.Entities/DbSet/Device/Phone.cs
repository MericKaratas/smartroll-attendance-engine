using AttendanceEngine.Entities.DbSet.Users;

namespace AttendanceEngine.Entities.DbSet.Device;

public class Phone : Device
{
    public required User User { get; set; }
}