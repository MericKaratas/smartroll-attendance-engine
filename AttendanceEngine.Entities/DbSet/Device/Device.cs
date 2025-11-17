using System.ComponentModel.DataAnnotations;
using AttendanceEngine.Common.Validation;
using AttendanceEngine.Entities.DbSet.Academic;

namespace AttendanceEngine.Entities.DbSet.Device;

public class Device
{
    [Key]
    public required Guid Id { get; set; }
    
    [MacAddress]
    public required string MacAddress { get; set; }

    
    public required DateTime RegisteredAt { get; set; }
}