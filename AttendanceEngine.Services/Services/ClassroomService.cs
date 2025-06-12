using AttendanceEngine.DataService.Repositories.Common;
using AttendanceEngine.Entities.DbSet.Academic;
using AttendanceEngine.Services.Services.Interfaces;

namespace AttendanceEngine.Services.Services;

public class ClassroomService(IUnitOfWork unitOfWork) : IClassroomService
{
    public async Task<(bool Status, string Message)> CreateClassroom(string name, string? location)
    {
        var classroom = new Classroom
        {
            Id = Guid.NewGuid(),
            Name = name,
            Location = location
        };
        await unitOfWork.Classrooms.Add(classroom);
        
        var result = await unitOfWork.CommitAsync();
        return result
            ? (true, "Classroom created successfully")
            : (false, "Failed to create classroom");
    }
}