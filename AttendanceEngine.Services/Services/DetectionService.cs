using AttendanceEngine.DataService.Repositories.Common;
using AttendanceEngine.Entities.DbSet.Device;
using AttendanceEngine.Services.Services.Interfaces;

namespace AttendanceEngine.Services.Services;

public class DetectionService(IUnitOfWork unitOfWork) : IDetectionService
{
    public async Task<(bool Status, string Message)> HandleDetection(string[] owners, Guid classroomId)
    {
        var classroom = await unitOfWork.Classrooms.GetByKey(classroomId);
        if(classroom == null) return (false, "Classroom not found");
        var count = 0;
        foreach (var owner in owners)
        {
            var student = await unitOfWork.Students.GetByKey(owner);
            if(student == null) continue;

            var detection = new Detection()
            {
                Classroom = classroom,
                Student = student
            };
            
            await unitOfWork.Detections.Add(detection);
            count++;
        }
        
        var result = await unitOfWork.CommitAsync();
        return result ? (true, "Registered " + count + " detections") : (false, "Failed to handle detection");
    }
}