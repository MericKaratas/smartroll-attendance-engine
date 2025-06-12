using AttendanceEngine.DataService.Data;
using AttendanceEngine.DataService.Repositories.Interfaces;

namespace AttendanceEngine.DataService.Repositories.Common;

public interface IUnitOfWork
{
    
    AttendanceContext Context { get; }
    IUserRepository Users { get; }
    
    IStaffRepository Staffs { get; }
    
    IStudentRepository Students { get; }
    
    IDeviceRepository Devices { get; }
    
    ISessionRepository Sessions { get; }
    
    ICourseRepository Courses { get; }
    
    IClassroomRepository Classrooms { get; }
    
    IIdentityRepository Identities { get; }
    
    IDetectionRepository Detections { get; }
    
    IIdentificationRepository Identifications { get; }
    
    bool Commit();
    
    Task<bool> CommitAsync();
    
}