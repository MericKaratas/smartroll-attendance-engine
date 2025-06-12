using AttendanceEngine.Entities.DbSet.Users;

namespace AttendanceEngine.Services.Services.Interfaces;

public interface IJwtService
{
    string GenerateToken(User user);
}