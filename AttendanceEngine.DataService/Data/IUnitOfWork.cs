using AttendanceEngine.Entities.DbSet.Academic;
using AttendanceEngine.Entities.DbSet.Device;
using AttendanceEngine.Entities.DbSet.Identity;
using AttendanceEngine.Entities.DbSet.Users;

namespace AttendanceEngine.DataService.Data;

public interface IUnitOfWork
{
    AttendanceContext Context { get; }
    
    IRepository<string, User> Users { get; }
    
    IRepository<string, Staff> Staffs { get; }
    
    IRepository<string, Student> Students { get; }
    
    IRepository<Guid, Phone> Phones { get; }
    IRepository<Guid, Broadcaster> Broadcasters { get; }
    IRepository<Guid, Broadcast> Broadcasts { get; }
    
    IRepository<Guid, Session> Sessions { get; }
    
    IRepository<Guid, RepeatingSession> RepeatingSessions { get; }
    
    IRepository<Guid, Course> Courses { get; }
    
    IRepository<Guid, Classroom> Classrooms { get;  }
    
    IRepository<Guid, Identity> Identities { get; }
    
    IRepository<Guid, Detection> Detections { get; }
    
    IRepository<Guid, Identification> Identifications { get; }
    IRepository<Guid, Attendance> Attendances { get; }
    
    bool Commit();
    
    Task<bool> CommitAsync();
    
}