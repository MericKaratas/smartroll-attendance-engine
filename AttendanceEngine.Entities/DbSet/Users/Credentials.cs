using System.ComponentModel.DataAnnotations;

namespace AttendanceEngine.Entities.DbSet.Users;

public class Credentials
{
    [MaxLength(512)]
    public required byte[] PasswordHash { get; set; }
    
    [MaxLength(128)]
    public required byte[] PasswordSalt { get; set; }
}