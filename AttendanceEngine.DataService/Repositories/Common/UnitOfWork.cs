using AttendanceEngine.DataService.Data;
using AttendanceEngine.DataService.Repositories.Interfaces;
using Microsoft.Extensions.Logging;

namespace AttendanceEngine.DataService.Repositories.Common;

public class UnitOfWork(AttendanceContext context, ILoggerFactory loggerFactory) : IUnitOfWork, IDisposable
{
    private IUserRepository? _userRepository;
    private IStudentRepository? _studentRepository;
    private IStaffRepository? _staffRepository;
    private IDeviceRepository? _deviceRepository;
    private ISessionRepository? _sessionRepository;
    private ICourseRepository? _courseRepository;
    private IClassroomRepository? _classroomRepository;
    private IIdentityRepository? _identityRepository;
    private IDetectionRepository? _detectionRepository;
    private IIdentificationRepository? _identificationRepository;

    public IUserRepository Users => _userRepository ??= new UserRepository(
        context, loggerFactory.CreateLogger<UserRepository>());
    
    public IStudentRepository Students => _studentRepository ??= new StudentRepository(
        context, loggerFactory.CreateLogger<StudentRepository>());

    public IStaffRepository Staffs => _staffRepository ??= new StaffRepository(
        context, loggerFactory.CreateLogger<StaffRepository>());

    public IDeviceRepository Devices => _deviceRepository ??= new DeviceRepository(
        context, loggerFactory.CreateLogger<DeviceRepository>());

    public ISessionRepository Sessions => _sessionRepository ??= new SessionRepository(
        context, loggerFactory.CreateLogger<SessionRepository>());

    public ICourseRepository Courses => _courseRepository ??= new CourseRepository(
        context, loggerFactory.CreateLogger<CourseRepository>());

    public IClassroomRepository Classrooms => _classroomRepository ??= new ClassroomRepository(
        context, loggerFactory.CreateLogger<ClassroomRepository>());
    
    public IIdentityRepository Identities => _identityRepository ??= new IdentityRepository(
        context, loggerFactory.CreateLogger<IdentityRepository>());

    public IDetectionRepository Detections => _detectionRepository ??= new DetectionRepository(
        context, loggerFactory.CreateLogger<DetectionRepository>());

    public IIdentificationRepository Identifications => _identificationRepository ??= new IdentificationRepository(
        context, loggerFactory.CreateLogger<IdentificationRepository>());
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