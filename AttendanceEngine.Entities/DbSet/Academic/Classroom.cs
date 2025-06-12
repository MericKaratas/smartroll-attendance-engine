using System.ComponentModel.DataAnnotations;

namespace AttendanceEngine.Entities.DbSet.Academic;

public class Classroom
{
    [Key]
    public Guid Id { get; set; }
    
    [MaxLength(64)]
    public string Name { get; set; } = string.Empty;
    
    [MaxLength(256)]
    public string? Location { get; set; }
    
}