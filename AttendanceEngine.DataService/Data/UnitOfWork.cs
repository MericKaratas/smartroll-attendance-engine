using AttendanceEngine.Entities.DbSet.Academic;
using AttendanceEngine.Entities.DbSet.Device;
using AttendanceEngine.Entities.DbSet.Identity;
using AttendanceEngine.Entities.DbSet.Users;

namespace AttendanceEngine.DataService.Data;

public class UnitOfWork(
    AttendanceContext context, 
    IRepository<string, User> users,
    IRepository<string, Staff> staffs,
    IRepository<string, Student> students,
    IRepository<Guid, Phone> phones,
    IRepository<Guid, Broadcaster> devices,
    IRepository<Guid, Broadcast> broadcasts,
    IRepository<Guid, Session> sessions,
    IRepository<Guid, RepeatingSession> repeatingSessions,
    IRepository<Guid, Course> courses,
    IRepository<Guid, Classroom> classrooms,
    IRepository<Guid, Identity> identities,
    IRepository<Guid, Detection> detections,
    IRepository<Guid, Identification> identifications,
    IRepository<Guid, Attendance> attendances
    ) : IUnitOfWork, IDisposable
{
    public IRepository<string, User> Users => users;
    public IRepository<string, Student> Students => students;
    public IRepository<string, Staff> Staffs => staffs;
    public IRepository<Guid, Phone> Phones => phones;
    public IRepository<Guid, Broadcaster> Broadcasters => devices;
    public IRepository<Guid, Broadcast> Broadcasts => broadcasts;
    public IRepository<Guid, Session> Sessions => sessions;
    public IRepository<Guid, RepeatingSession> RepeatingSessions => repeatingSessions;
    public IRepository<Guid, Course> Courses => courses;
    public IRepository<Guid, Classroom> Classrooms => classrooms;
    public IRepository<Guid, Identity> Identities => identities;
    public IRepository<Guid, Detection> Detections => detections;
    public IRepository<Guid, Identification> Identifications => identifications;
    public IRepository<Guid, Attendance> Attendances => attendances;
    
    public AttendanceContext Context => context;

    public bool Commit()
    {
        var result = context.SaveChanges();
        return result > 0;
    }

    public async Task<bool> CommitAsync()
    {
        var result = await context.SaveChangesAsync();
        return result > 0;
    }
    
    public void Dispose()
    {
        context.Dispose();
    }
}