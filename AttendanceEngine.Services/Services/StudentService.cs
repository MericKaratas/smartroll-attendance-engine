using AttendanceEngine.DataService.Repositories.Common;
using AttendanceEngine.Entities.DbSet.Users;
using AttendanceEngine.Services.Services.Interfaces;

namespace AttendanceEngine.Services.Services;

public class StudentService(IUnitOfWork unitOfWork) : IStudentService
{
    public async Task<(bool Success, string Message)> CreateStudent(string username, string name, string studentNumber, string department, string advisorUsername)
    {
        
        var exists = await unitOfWork.Users.IsExist(username);
        
        if(exists) return (false, "Username already exists");

        
        var advisor = await unitOfWork.Staffs.GetByKey(advisorUsername);
        if(advisor == null) return (false, "Advisor does not exist");
        
        var student = new Student
        {
            Username = username,
            Name = name,
            StudentNumber = studentNumber,
            Department = department,
            Advisor = advisor
        };
        
        await unitOfWork.Students.Add(student);
        var result = await unitOfWork.CommitAsync();

        return result ? (true, "Successfully created student entry") : (false, "Failed to create student");
    }

    public async Task<(bool Success, string Message)> DeleteStudent(string username)
    {
        var exists = await unitOfWork.Students.IsExist(username);
    
        if (!exists) 
            return (false, "Student not found");
    
        await unitOfWork.Students.Delete(username);
        
        var result = await unitOfWork.CommitAsync();
        
        return !result ? (false, "Failed to delete student") : (true, "Student deleted successfully");
    }
}