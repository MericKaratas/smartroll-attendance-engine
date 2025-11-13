using AttendanceEngine.DataService.Data;
using AttendanceEngine.Entities.DbSet.Academic;
using AttendanceEngine.Services.Dtos.Course;
using AttendanceEngine.Services.Services.Common;
using AttendanceEngine.Services.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AttendanceEngine.Services.Services;

public class CourseService(
    IUnitOfWork unitOfWork
) : CrudServiceBase<Guid, Course, CourseCreateDto, CourseUpdateDto, CourseReadDto>(
        unitOfWork,
        unitOfWork.Courses,
        MapCreateToEntity,
        MapUpdateToEntity,
        MapEntityToRead
    ),
    ICourseService
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    
    private const string CourseNotFoundMessage = "Course not found.";
    private const string StudentNotFoundMessage = "Student not found.";
    private const string AddStudentFailedMessage = "Failed to add student.";
    private const string StudentNotEnrolledMessage = "Student not enrolled in the course.";
    private const string RemoveStudentFailedMessage = "Failed to remove student.";
    private const string StaffNotFoundMessage = "Staff member not found.";
    private const string AddTeacherFailedMessage = "Failed to add teacher.";
    private const string TeacherNotAssignedMessage = "Teacher not assigned to the course.";
    private const string RemoveTeacherFailedMessage = "Failed to remove teacher.";
    
    public override async Task<ServiceResult<CourseReadDto>> GetByIdAsync(Guid id)
    {
        var entity = await _unitOfWork.Courses.Table
            .Include(c => c.RepeatingSessions)
            .FirstOrDefaultAsync(c => c.Id == id);
        
        return entity is null
            ? ServiceResult<CourseReadDto>.NotFound(CourseNotFoundMessage)
            : ServiceResult<CourseReadDto>.Ok(await MapEntityToRead(entity));
    }

    public override async Task<ServiceResult<IEnumerable<CourseReadDto>>> GetAllAsync()
    {
        var entities = await _unitOfWork.Courses.Table
            .Include(c => c.RepeatingSessions)
            .ToListAsync();
        
        var results = await Task.WhenAll(entities.Select(MapEntityToRead));
        return ServiceResult<IEnumerable<CourseReadDto>>.Ok(results);
    }

    public async Task<ServiceResult<bool>> AddStudentAsync(Guid courseId, string studentUsername)
    {
        var course = await _unitOfWork.Courses.Table
            .Include(c => c.Students)
            .FirstOrDefaultAsync(c => c.Id == courseId);
        if (course is null)
            return ServiceResult<bool>.NotFound(CourseNotFoundMessage);

        var student = await _unitOfWork.Students.GetByKey(studentUsername);
        if (student is null)
            return ServiceResult<bool>.NotFound(StudentNotFoundMessage);

        if (course.Students.Any(s => s.Username == studentUsername))
            return ServiceResult<bool>.Ok(true);

        course.Students.Add(student);
        await _unitOfWork.Courses.Update(course);
        var success = await _unitOfWork.CommitAsync();

        return success
            ? ServiceResult<bool>.Ok(true)
            : ServiceResult<bool>.Internal(AddStudentFailedMessage);
    }

    public async Task<ServiceResult<bool>> RemoveStudentAsync(Guid courseId, string studentUsername)
    {
        var course = await _unitOfWork.Courses.Table
            .Include(c => c.Students)
            .FirstOrDefaultAsync(c => c.Id == courseId);
        if (course is null)
            return ServiceResult<bool>.NotFound(CourseNotFoundMessage);

        var student = course.Students.FirstOrDefault(s => s.Username == studentUsername);
        if (student is null)
            return ServiceResult<bool>.NotFound(StudentNotEnrolledMessage);

        course.Students.Remove(student);
        await _unitOfWork.Courses.Update(course);
        var success = await _unitOfWork.CommitAsync();

        return success
            ? ServiceResult<bool>.Ok(true)
            : ServiceResult<bool>.Internal(RemoveStudentFailedMessage);
    }

    public async Task<ServiceResult<bool>> AddTeacherAsync(Guid courseId, string staffUsername)
    {
        var course = await _unitOfWork.Courses.Table
            .Include(c => c.Teachers)
            .FirstOrDefaultAsync(c => c.Id == courseId);
        if (course is null)
            return ServiceResult<bool>.NotFound(CourseNotFoundMessage);

        var teacher = await _unitOfWork.Staffs.GetByKey(staffUsername);
        if (teacher is null)
            return ServiceResult<bool>.NotFound(StaffNotFoundMessage);

        if (course.Teachers.Any(t => t.Username == staffUsername))
            return ServiceResult<bool>.Ok(true);

        course.Teachers.Add(teacher);
        await _unitOfWork.Courses.Update(course);
        var success = await _unitOfWork.CommitAsync();

        return success
            ? ServiceResult<bool>.Ok(true)
            : ServiceResult<bool>.Internal(AddTeacherFailedMessage);
    }

    public async Task<ServiceResult<bool>> RemoveTeacherAsync(Guid courseId, string staffUsername)
    {
        var course = await _unitOfWork.Courses.Table
            .Include(c => c.Teachers)
            .FirstOrDefaultAsync(c => c.Id == courseId);
        if (course is null)
            return ServiceResult<bool>.NotFound(CourseNotFoundMessage);

        var teacher = course.Teachers.FirstOrDefault(t => t.Username == staffUsername);
        if (teacher is null)
            return ServiceResult<bool>.NotFound(TeacherNotAssignedMessage);

        course.Teachers.Remove(teacher);
        await _unitOfWork.Courses.Update(course);
        var success = await _unitOfWork.CommitAsync();

        return success
            ? ServiceResult<bool>.Ok(true)
            : ServiceResult<bool>.Internal(RemoveTeacherFailedMessage);
    }

    private static Task<Course> MapCreateToEntity(CourseCreateDto dto) =>
        Task.FromResult(new Course
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Code = dto.Code 
        });

    private static Task<Course> MapUpdateToEntity(CourseUpdateDto dto, Course entity)
    {
        entity.Name = dto.Name;
        entity.Code = dto.Code;
        return Task.FromResult(entity);
    }

    private static Task<CourseReadDto> MapEntityToRead(Course entity) => 
        Task.FromResult(
            new CourseReadDto
            {
                Id = entity.Id,
                Name = entity.Name,
                Code = entity.Code,
                RepeatingSessionIds = entity.RepeatingSessions.Select(wl => wl.Id).ToList()
            }
        );
}