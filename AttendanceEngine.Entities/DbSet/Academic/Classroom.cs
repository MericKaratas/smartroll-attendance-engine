using System.ComponentModel.DataAnnotations;

namespace AttendanceEngine.Entities.DbSet.Academic;

public class Classroom
{
    [Key]
    public Guid Id { get; set; }
    
    [MaxLength(64)]
    public required string Name { get; set; }
    
    [MaxLength(256)]
    public string? Location { get; set; }
    
    public ICollection<Device.Device> Devices { get; set; } = new List<Device.Device>();
}