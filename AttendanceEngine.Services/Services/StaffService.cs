using AttendanceEngine.DataService.Repositories.Common;
using AttendanceEngine.Entities.DbSet.Users;
using AttendanceEngine.Services.Services.Interfaces;

namespace AttendanceEngine.Services.Services;

public class StaffService(IUnitOfWork unitOfWork) : IStaffService
{
    public async Task<(bool Success, string Message)> CreateStaff(string username, string name, bool admin)
    {
        var exists = await unitOfWork.Users.IsExist(username);
        
        if(exists) return (false, "Username already exists");
        
        var staff = new Staff
        {
            Username = username,
            Name = name,
            IsAdmin = admin
        };
        
        await unitOfWork.Staffs.Add(staff);
        var result = await unitOfWork.CommitAsync();
        
        return result ? (true, "Successfully created staff entry") : (false, "Failed to create staff");
    }

    public async Task<(bool Success, string Message)> DeleteStaff(string username)
    {
        var exists = await unitOfWork.Staffs.IsExist(username);
    
        if (!exists) 
            return (false, "Staff not found");
    
        await unitOfWork.Staffs.Delete(username);
        
        var result = await unitOfWork.CommitAsync();
        
        return !result ? (false, "Failed to delete staff") : (true, "Staff deleted successfully");
    }
}