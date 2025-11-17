using AttendanceEngine.DataService.Data;
using AttendanceEngine.Entities.DbSet.Academic;
using AttendanceEngine.Services.Dtos.RepeatingSession;
using AttendanceEngine.Services.Services.Common;
using AttendanceEngine.Services.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AttendanceEngine.Services.Services;

public class RepeatingSessionService(IUnitOfWork unitOfWork ) 
    : CrudServiceBase<Guid, RepeatingSession, RepeatingSessionCreateDto, RepeatingSessionUpdateDto, RepeatingSessionReadDto>(
        unitOfWork,
        unitOfWork.RepeatingSessions,
        dto => MapCreateToEntity(unitOfWork, dto),
        (dto, entity) => MapUpdateToEntity(unitOfWork, dto, entity),
        MapEntityToRead
    ),
    IRepeatingSessionService
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    private const string RepeatingSessionNotFoundMessage = "Repeating session not found.";
    private const string CourseNotFoundMessage = "Course not found.";
    private const string ClassroomNotFoundMessage = "Classroom not found.";
    private const string CreateFailedMessage = "Failed to create repeating session.";
    private const string UpdateFailedMessage = "Failed to update repeating session.";
    private const string RetrieveFailedMessage = "Failed to retrieve repeating session.";
    private const string InvalidDateRangeMessage = "End date must be after start date.";
    private const string InvalidTimeRangeMessage = "End time must be after start time.";

    public override async Task<ServiceResult<RepeatingSessionReadDto>> GetByIdAsync(Guid id)
    {
        try
        {
            var entity = await _unitOfWork.RepeatingSessions.Table
                .Include(rs => rs.Course)
                .Include(rs => rs.Classroom)
                .Include(rs => rs.Sessions)
                .FirstOrDefaultAsync(rs => rs.Id == id);

            return entity is null
                ? ServiceResult<RepeatingSessionReadDto>.NotFound(RepeatingSessionNotFoundMessage)
                : ServiceResult<RepeatingSessionReadDto>.Ok(await MapEntityToRead(entity));
        }
        catch (Exception)
        {
            return ServiceResult<RepeatingSessionReadDto>.Internal(RetrieveFailedMessage);
        }
    }

    public override async Task<ServiceResult<IEnumerable<RepeatingSessionReadDto>>> GetAllAsync()
    {
        try
        {
            var entities = await _unitOfWork.RepeatingSessions.Table
                .Include(rs => rs.Course)
                .Include(rs => rs.Classroom)
                .Include(rs => rs.Sessions)
                .ToListAsync();
            
            var dtos = await Task.WhenAll(entities.Select(MapEntityToRead));
            return ServiceResult<IEnumerable<RepeatingSessionReadDto>>.Ok(dtos);
        }
        catch (Exception)
        {
            return ServiceResult<IEnumerable<RepeatingSessionReadDto>>.Internal(RetrieveFailedMessage);
        }
    }

    public override async Task<ServiceResult<RepeatingSessionReadDto>> CreateAsync(RepeatingSessionCreateDto dto)
    {
        if (dto.EndDate < dto.StartDate)
            return ServiceResult<RepeatingSessionReadDto>.ValidationError(InvalidDateRangeMessage);

        if (dto.EndTime <= dto.StartTime)
            return ServiceResult<RepeatingSessionReadDto>.ValidationError(InvalidTimeRangeMessage);

        var classroom = dto.ClassroomId is var classroomId
            ? await _unitOfWork.Classrooms.GetByKey(classroomId)
            : null;

        if (classroom is null)
            return ServiceResult<RepeatingSessionReadDto>.NotFound(ClassroomNotFoundMessage);

        var entity = await MapCreateToEntity(_unitOfWork, dto);

        var sessions = GenerateSessionsForWindow(entity, dto, classroom).ToList();
        foreach (var session in sessions)
            entity.Sessions.Add(session);

        await _unitOfWork.RepeatingSessions.Add(entity);
        foreach (var session in sessions)
            await _unitOfWork.Sessions.Add(session);

        var committed = await _unitOfWork.CommitAsync();
        return !committed 
            ? ServiceResult<RepeatingSessionReadDto>.Internal(CreateFailedMessage) 
            : ServiceResult<RepeatingSessionReadDto>.Created(await MapEntityToRead(entity));
    }

    public override async Task<ServiceResult<bool>> UpdateAsync(Guid id, RepeatingSessionUpdateDto dto)
    {
        var entity = await _unitOfWork.RepeatingSessions.Table
            .Include(rs => rs.Course)
            .Include(rs => rs.Classroom)
            .FirstOrDefaultAsync(rs => rs.Id == id);

        if (entity is null)
            return ServiceResult<bool>.NotFound(RepeatingSessionNotFoundMessage);

        if (dto.EndDate < dto.StartDate)
            return ServiceResult<bool>.ValidationError(InvalidDateRangeMessage);

        if (dto.EndTime <= dto.StartTime)
            return ServiceResult<bool>.ValidationError(InvalidTimeRangeMessage);

        try
        {
            await MapUpdateToEntity(_unitOfWork, dto, entity);

            await _unitOfWork.RepeatingSessions.Update(entity);
            var committed = await _unitOfWork.CommitAsync();

            return committed
                ? ServiceResult<bool>.Ok(true)
                : ServiceResult<bool>.Internal(UpdateFailedMessage);
        } catch (Exception)
        {
            return ServiceResult<bool>.Internal(UpdateFailedMessage);
        }
    }
    
    private static IEnumerable<Session> GenerateSessionsForWindow(
        RepeatingSession repeatingSession,
        RepeatingSessionCreateDto dto,
        Classroom classroom)
    {
        var firstOccurrence = AlignToDayOfWeek(dto.StartDate.Date, dto.DayOfWeek);
        if (firstOccurrence < dto.StartDate.Date)
            firstOccurrence = firstOccurrence.AddDays(7);

        for (var current = firstOccurrence; current <= dto.EndDate.Date; current = current.AddDays(7))
        {
            var startDateTime = current.Add(dto.StartTime.ToTimeSpan());
            var endDateTime = current.Add(dto.EndTime.ToTimeSpan());

            yield return new Session
            {
                Id = Guid.NewGuid(),
                StartTime = startDateTime,
                EndTime = endDateTime,
                Classroom = classroom,
                Course = repeatingSession.Course,
                RepeatingSession = repeatingSession
            };
        }
    }

    private static DateTime AlignToDayOfWeek(DateTime date, DayOfWeek targetDay)
    {
        var offset = ((int)targetDay - (int)date.DayOfWeek + 7) % 7;
        return date.AddDays(offset);
    }

    private static async Task<RepeatingSession> MapCreateToEntity(
        IUnitOfWork unitOfWork,
        RepeatingSessionCreateDto dto)
    {
        var course = await unitOfWork.Courses.GetByKey(dto.CourseId) 
                     ?? throw new InvalidOperationException(CourseNotFoundMessage);
        
        var classroom = await unitOfWork.Classrooms.GetByKey(dto.ClassroomId) 
                        ?? throw new InvalidOperationException(ClassroomNotFoundMessage);

        return new RepeatingSession
        {
            Id = Guid.NewGuid(),
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            DayOfWeek = dto.DayOfWeek,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime,
            Course = course,
            Classroom = classroom
        };
    }

    private static async Task<RepeatingSession> MapUpdateToEntity(
        IUnitOfWork unitOfWork,
        RepeatingSessionUpdateDto dto,
        RepeatingSession entity)
    {
        var course = await unitOfWork.Courses.GetByKey(dto.CourseId) 
                     ?? throw new InvalidOperationException(CourseNotFoundMessage);
        
        var classroom = await unitOfWork.Classrooms.GetByKey(dto.ClassroomId) 
                        ?? throw new InvalidOperationException(ClassroomNotFoundMessage);

        entity.StartDate = dto.StartDate;
        entity.EndDate = dto.EndDate;
        entity.DayOfWeek = dto.DayOfWeek;
        entity.StartTime = dto.StartTime;
        entity.EndTime = dto.EndTime;
        entity.Course = course;
        entity.Classroom = classroom;

        return entity;
    }

    private static Task<RepeatingSessionReadDto> MapEntityToRead(RepeatingSession entity) =>
        Task.FromResult(new RepeatingSessionReadDto
        {
            Id = entity.Id,
            StartDate = entity.StartDate,
            EndDate = entity.EndDate,
            DayOfWeek = entity.DayOfWeek,
            StartTime = entity.StartTime,
            EndTime = entity.EndTime,
            CourseId = entity.Course.Id,
            ClassroomId = entity.Classroom.Id
        });
}