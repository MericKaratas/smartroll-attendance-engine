using System.ComponentModel.DataAnnotations;

namespace AttendanceEngine.Entities.DbSet.Users;

public class User
{
    [Key]
    [MaxLength(64)]
    public required string Username { get; set; }
    
    [MaxLength(256)]
    public required string Name { get; set; }
    
    [EmailAddress]
    [MaxLength(256)]
    public string? Email { get; set; }
    
    [Phone]
    public string? Phone { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public Credentials? Credentials { get; set; }
}