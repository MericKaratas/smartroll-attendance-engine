using AttendanceEngine.Entities.DbSet.Schedule;
using AttendanceEngine.Entities.DbSet.Users;

namespace AttendanceEngine.Entities.DbSet.Academic;

public class Cancellation
{
    public required Guid Id { get; set; }
    
    public required string Reason { get; set; }
    
    public required Session Session { get; set; }
    
    public required User User { get; set; }
}