using System.Security.Cryptography;
using System.Text;
using AttendanceEngine.DataService.Data;
using AttendanceEngine.Entities.DbSet.Users;
using AttendanceEngine.Services.Dtos.Authentication;
using AttendanceEngine.Services.Services.Common;
using AttendanceEngine.Services.Services.Interfaces;

namespace AttendanceEngine.Services.Services;

public class AuthenticationService(IUnitOfWork unitOfWork, IJwtService jwtService) : IAuthenticationService
{
    
    public async Task<ServiceResult<AuthenticationResultDto>> AuthenticateAsync(AuthenticationRequestDto request)
    {
        var user = await unitOfWork.Users.GetByKey(request.Username);

        if (user == null) return ServiceResult<AuthenticationResultDto>.NotFound("User does not have an account");

        if (user.Credentials == null) return ServiceResult<AuthenticationResultDto>.ValidationError("User is not registered");

        if (!VerifyPassword(request.Password, user.Credentials.PasswordHash, user.Credentials.PasswordSalt))
            return ServiceResult<AuthenticationResultDto>.Unauthorized("Invalid username or password");

        var token = jwtService.GenerateToken(user);
        return ServiceResult<AuthenticationResultDto>.Ok(new AuthenticationResultDto(token));
    }

    public async Task<ServiceResult<RegistrationResultDto>> RegisterAsync(RegistrationRequestDto request)
    {
        var user = await unitOfWork.Users.GetByKey(request.Username);

        if (user == null) return ServiceResult<RegistrationResultDto>.NotFound("User does not have an account");

        var credentials = CreatePasswordHash(request.Password);

        user.Credentials = credentials;
        await unitOfWork.Users.Update(user);

        var result = await unitOfWork.CommitAsync();
        return result
            ? ServiceResult<RegistrationResultDto>.Created(new RegistrationResultDto("User registered successfully"))
            : ServiceResult<RegistrationResultDto>.Internal("Failed to register user");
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