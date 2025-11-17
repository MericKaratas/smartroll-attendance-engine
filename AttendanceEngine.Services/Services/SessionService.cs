using AttendanceEngine.DataService.Data;
using AttendanceEngine.Entities.DbSet.Academic;
using AttendanceEngine.Services.Dtos.Session;
using AttendanceEngine.Services.Services.Common;
using AttendanceEngine.Services.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AttendanceEngine.Services.Services;

public class SessionService(
    IUnitOfWork unitOfWork
) : CrudServiceBase<Guid, Session, SessionCreateDto, SessionUpdateDto, SessionReadDto>(
        unitOfWork,
        unitOfWork.Sessions,
        dto => MapCreateToEntity(unitOfWork, dto),
        (dto, entity) => MapUpdateToEntity(unitOfWork, dto, entity),
        MapEntityToRead
    ),
    ISessionService
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    private const string SessionNotFoundMessage = "Session not found.";
    private const string ClassroomNotFoundMessage = "Classroom not found.";
    private const string CourseNotFoundMessage = "Course not found.";
    private const string WeeklyLessonNotFoundMessage = "Weekly lesson not found.";
    private const string UserNotFoundMessage = "User not found.";
    private const string CreateFailedMessage = "Failed to create session.";
    private const string UpdateFailedMessage = "Failed to update session.";
    private const string CancelFailedMessage = "Failed to cancel session.";
    private const string RetrieveFailedMessage = "Failed to retrieve session.";
    private const string ReactivateFailedMessage = "Failed to reactivate session.";
    private const string StudentNotFoundMessage = "Student not found.";

    public override async Task<ServiceResult<SessionReadDto>> GetByIdAsync(Guid id)
    {
        var entity = await _unitOfWork.Sessions.Table
            .Include(s => s.Classroom)
            .Include(s => s.Course)
            .Include(s => s.Cancellation)
            .FirstOrDefaultAsync(s => s.Id == id);

        try
        {
            return entity is null
                ? ServiceResult<SessionReadDto>.NotFound(SessionNotFoundMessage)
                : ServiceResult<SessionReadDto>.Ok(await MapEntityToRead(entity));
        }
        catch (Exception)
        {
            return ServiceResult<SessionReadDto>.Internal(RetrieveFailedMessage);
        }
    }

    public override async Task<ServiceResult<IEnumerable<SessionReadDto>>> GetAllAsync()
    {
        var entities = await _unitOfWork.Sessions.Table
            .Include(s => s.Classroom)
            .Include(s => s.Course)
            .Include(s => s.Cancellation)
            .ToListAsync();
        
        try
        {
            var tasks = entities.Select(MapEntityToRead);
            var combined = await Task.WhenAll(tasks);
            return ServiceResult<IEnumerable<SessionReadDto>>.Ok(combined);
        } 
        catch (Exception)
        {
            return ServiceResult<IEnumerable<SessionReadDto>>.Internal(RetrieveFailedMessage);
        }
    }

    public override async Task<ServiceResult<SessionReadDto>> CreateAsync(SessionCreateDto dto)
    {
        var classroom = await _unitOfWork.Classrooms.GetByKey(dto.ClassroomId);
        if (classroom is null)
            return ServiceResult<SessionReadDto>.NotFound(ClassroomNotFoundMessage);

        var course = await _unitOfWork.Courses.GetByKey(dto.CourseId);
        if (course is null)
            return ServiceResult<SessionReadDto>.NotFound(CourseNotFoundMessage);

        if (dto.RepeatingSessionId.HasValue)
        {
            var weeklyLesson = await _unitOfWork.Context.Set<RepeatingSession>().FindAsync(dto.RepeatingSessionId.Value);
            if (weeklyLesson is null)
                return ServiceResult<SessionReadDto>.NotFound(WeeklyLessonNotFoundMessage);
        }

        var entity = await MapCreateToEntity(unitOfWork, dto);
        entity.Classroom = classroom;
        entity.Course = course;

        await _unitOfWork.Sessions.Add(entity);
        var success = await _unitOfWork.CommitAsync();
        if (!success)
            return ServiceResult<SessionReadDto>.Internal(CreateFailedMessage);

        var readDto = await MapEntityToRead(entity);
        return ServiceResult<SessionReadDto>.Created(readDto);

    }

    public override async Task<ServiceResult<bool>> UpdateAsync(Guid id, SessionUpdateDto dto)
    {
        var entity = await _unitOfWork.Sessions.Table
            .Include(s => s.Classroom)
            .Include(s => s.Course)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (entity is null)
            return ServiceResult<bool>.NotFound(SessionNotFoundMessage);

        var classroom = await _unitOfWork.Classrooms.GetByKey(dto.ClassroomId);
        if (classroom is null)
            return ServiceResult<bool>.NotFound(ClassroomNotFoundMessage);

        var course = await _unitOfWork.Courses.GetByKey(dto.CourseId);
        if (course is null)
            return ServiceResult<bool>.NotFound(CourseNotFoundMessage);

        if (dto.RepeatingSessionId.HasValue)
        {
            var weeklyLesson = await _unitOfWork.Context.Set<RepeatingSession>().FindAsync(dto.RepeatingSessionId.Value);
            if (weeklyLesson is null)
                return ServiceResult<bool>.NotFound(WeeklyLessonNotFoundMessage);
        }

        await MapUpdateToEntity(unitOfWork, dto, entity);
        entity.Classroom = classroom;
        entity.Course = course;

        await _unitOfWork.Sessions.Update(entity);
        var success = await _unitOfWork.CommitAsync();
        return success
            ? ServiceResult<bool>.Ok(true)
            : ServiceResult<bool>.Internal(UpdateFailedMessage);
    }

    public async Task<ServiceResult<bool>> CancelSessionAsync(Guid sessionId, SessionCancelDto dto)
    {
        var session = await _unitOfWork.Sessions.Table
            .Include(s => s.Cancellation)
            .FirstOrDefaultAsync(s => s.Id == sessionId);

        if (session is null)
            return ServiceResult<bool>.NotFound(SessionNotFoundMessage);

        if (session.Cancellation is not null)
            return ServiceResult<bool>.Ok(true);

        var user = await _unitOfWork.Users.GetByKey(dto.UserId);
        if (user is null)
            return ServiceResult<bool>.NotFound(UserNotFoundMessage);

        session.Cancellation = new Cancellation
        {
            Id = Guid.NewGuid(),
            Reason = dto.Reason,
            Session = session,
            User = user
        };

        await _unitOfWork.Sessions.Update(session);
        var success = await _unitOfWork.CommitAsync();

        return success
            ? ServiceResult<bool>.Ok(true)
            : ServiceResult<bool>.Internal(CancelFailedMessage);
    }

    public async Task<ServiceResult<bool>> ReactivateSessionAsync(Guid sessionId)
    {
        var session = await _unitOfWork.Sessions.Table
            .Include(s => s.Cancellation)
            .FirstOrDefaultAsync(s => s.Id == sessionId);

        if (session is null)
            return ServiceResult<bool>.NotFound(SessionNotFoundMessage);

        if (session.Cancellation is null)
            return ServiceResult<bool>.Ok(true);

        session.Cancellation = null;

        await _unitOfWork.Sessions.Update(session);
        var success = await _unitOfWork.CommitAsync();

        return success
            ? ServiceResult<bool>.Ok(true)
            : ServiceResult<bool>.Internal(ReactivateFailedMessage);
    }
    
    public async Task<ServiceResult<SessionReadDto>> GetNextSessionForStudentAsync(string studentUsername)
    {
        var student = await _unitOfWork.Students.GetByKey(studentUsername);
        if (student is null)
            return ServiceResult<SessionReadDto>.NotFound(StudentNotFoundMessage);

        var now = DateTime.UtcNow;
        var nextSession = await _unitOfWork.Sessions.Table
            .Include(s => s.Classroom)
            .Include(s => s.Course)
            .Include(s => s.Cancellation)
            .Where(s => s.Course.Students.Any(st => st.Username == studentUsername) 
                        && s.StartTime > now 
                        && s.Cancellation == null)
            .OrderBy(s => s.StartTime)
            .FirstOrDefaultAsync();

        if (nextSession is null)
            return ServiceResult<SessionReadDto>.NotFound("No upcoming sessions found.");

        return ServiceResult<SessionReadDto>.Ok(await MapEntityToRead(nextSession));
    }

    private static async Task<Session> MapCreateToEntity(IUnitOfWork unitOfWork, SessionCreateDto dto)
    {
        var classroom = await unitOfWork.Classrooms.GetByKey(dto.ClassroomId);
        if (classroom is null)
            throw new InvalidOperationException(ClassroomNotFoundMessage);

        var course = await unitOfWork.Courses.GetByKey(dto.CourseId);
        if (course is null)
            throw new InvalidOperationException(CourseNotFoundMessage);
    
        RepeatingSession? weeklyLesson = null;
        if (!dto.RepeatingSessionId.HasValue)
            return new Session
            {
                Id = Guid.NewGuid(),
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                Classroom = classroom,
                Course = course,
                RepeatingSession = weeklyLesson
            };
        
        weeklyLesson = await unitOfWork.Context.Set<RepeatingSession>().FindAsync(dto.RepeatingSessionId.Value);
        if (weeklyLesson is null)
            throw new InvalidOperationException(WeeklyLessonNotFoundMessage);

        return new Session
        {
            Id = Guid.NewGuid(),
            StartTime = dto.StartTime,
            EndTime = dto.EndTime,
            Classroom = classroom,
            Course = course,
            RepeatingSession = weeklyLesson
        };
    }
    
    private static async Task<Session> MapUpdateToEntity(IUnitOfWork unitOfWork, SessionUpdateDto dto, Session entity)
    {
        var classroom = await unitOfWork.Classrooms.GetByKey(dto.ClassroomId);
        if (classroom is null) return entity;

        var course = await unitOfWork.Courses.GetByKey(dto.CourseId);
        if (course is null) return entity;

        RepeatingSession? weeklyLesson = null;
        if (dto.RepeatingSessionId.HasValue)
        {
            weeklyLesson = await unitOfWork.Context.Set<RepeatingSession>().FindAsync(dto.RepeatingSessionId.Value);
            if (weeklyLesson is null) return entity;
        }

        entity.StartTime = dto.StartTime;
        entity.EndTime = dto.EndTime;
        entity.Classroom = classroom;
        entity.Course = course;
        entity.RepeatingSession = weeklyLesson;
        
        return entity;
    }

    private static Task<SessionReadDto> MapEntityToRead(Session entity) =>
        Task.FromResult(
            new SessionReadDto
            {
                Id = entity.Id,
                StartTime = entity.StartTime,
                EndTime = entity.EndTime,
                ClassroomId = entity.Classroom.Id,
                CourseId = entity.Course.Id,
                RepeatingSessionId = entity.RepeatingSession?.Id,
                IsCancelled = entity.Cancellation is not null,
                CancellationId = entity.Cancellation?.Id
            });
}