using System.Security.Cryptography;
using System.Text;
using AttendanceEngine.DataService.Repositories.Common;
using AttendanceEngine.Entities.DbSet.Users;
using AttendanceEngine.Services.Services.Interfaces;

namespace AttendanceEngine.Services.Services;

public class AuthenticationService(IUnitOfWork unitOfWork, IJwtService jwtService) : IAuthenticationService
{
    
    public async Task<(bool Success, string Message, string? Token)> AuthenticateAsync(string username, string password)
    {
        var user = await unitOfWork.Users.GetByKey(username);
        
        if(user == null) return (false, "User does not have an account", null);
        
        if(user.Credentials == null) return (false, "User is not registered", null);
        
        if(!VerifyPassword(password, user.Credentials.PasswordHash, user.Credentials.PasswordSalt))
            return (false, "Invalid username or password", null);

        var token = jwtService.GenerateToken(user);

        return (true, "Authenticated successfully", token);
    }

    public async Task<(bool Success, string Message)> RegisterAsync(string username, string password)
    {
        var user = await unitOfWork.Users.GetByKey(username);
        
        if(user == null) return (false, "User does not have an account");
        
        var credentials = CreatePasswordHash(password);
        
        user.Credentials = credentials;
        await unitOfWork.Users.Update(user);
        
        var result = await unitOfWork.CommitAsync();
        return result
            ? (true, "User registered successfully")
            : (false, "Failed to register user");
    }

    public async Task<bool> HasCredentials(string username)
    {
        var user = await unitOfWork.Users.GetByKey(username);
        return user?.Credentials != null;
    }
    
    private static Credentials CreatePasswordHash(string password)
    {
        using var hmac = new HMACSHA512();

        return new Credentials
        {
            PasswordSalt = hmac.Key,
            PasswordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password))
        };
    }

    private static bool VerifyPassword(string password, byte[] hash, byte[] salt)
    {
        using var hmac = new HMACSHA512(salt);
        var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));

        return !computedHash.Where((t, i) => t != hash[i]).Any();
    }

}