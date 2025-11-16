using System.ComponentModel.DataAnnotations;
using AttendanceEngine.Entities.DbSet.Schedule;
using AttendanceEngine.Entities.DbSet.Users;

namespace AttendanceEngine.Entities.DbSet.Identity;

public class Identification
{
    [Key]
    public Guid Id { get; set; }
    
    public required Session Session { get; set; }
    
    public required Student Student { get; set; }
    
    public required float AverageDistance { get; set; }
    
    public required DateTime IdentifiedAt { get; set; }
}