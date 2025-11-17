using AttendanceEngine.DataService.Data;
using AttendanceEngine.Entities.DbSet.Users;
using AttendanceEngine.Services.Dtos.Student;
using AttendanceEngine.Services.Services.Common;
using AttendanceEngine.Services.Services.Interfaces;

namespace AttendanceEngine.Services.Services;

public class StudentService(IUnitOfWork unitOfWork)
    : CrudServiceBase<string, Student, StudentCreateDto, StudentUpdateDto, StudentReadDto>(
        unitOfWork,
        unitOfWork.Students,
        dto => MapCreateToEntity(unitOfWork, dto),
        (dto, entity) => MapUpdateToEntity(unitOfWork, dto, entity),
        MapEntityToRead)
    , IStudentService
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    private const string UsernameExistsMessage = "Username already exists.";
    private const string AdvisorNotFoundMessage = "Advisor does not exist.";

    public override async Task<ServiceResult<StudentReadDto>> CreateAsync(StudentCreateDto dto)
    {
        var usernameInUse = await _unitOfWork.Users.IsExist(dto.Username);
        if (usernameInUse)
            return ServiceResult<StudentReadDto>.Conflict(UsernameExistsMessage);

        var advisor = await _unitOfWork.Staffs.GetByKey(dto.AdvisorUsername);
        if (advisor is null)
            return ServiceResult<StudentReadDto>.NotFound(AdvisorNotFoundMessage);

        return await base.CreateAsync(dto);
    }

    private static async Task<Student> MapCreateToEntity(IUnitOfWork unitOfWork, StudentCreateDto dto)
    {
        var advisor = await unitOfWork.Staffs.GetByKey(dto.AdvisorUsername)
                     ?? throw new InvalidOperationException(AdvisorNotFoundMessage);

        return new Student
        {
            Username = dto.Username,
            Name = dto.Name,
            Department = dto.Department,
            Year = dto.Year,
            Semester = dto.Semester,
            Advisor = advisor
        };
    }

    private static async Task<Student> MapUpdateToEntity(IUnitOfWork unitOfWork, StudentUpdateDto dto, Student entity)
    {
        var advisor = await unitOfWork.Staffs.GetByKey(dto.AdvisorUsername)
                     ?? throw new InvalidOperationException(AdvisorNotFoundMessage);

        entity.Name = dto.Name;
        entity.Department = dto.Department;
        entity.Year = dto.Year;
        entity.Semester = dto.Semester;
        entity.Advisor = advisor;

        return entity;
    }

    private static Task<StudentReadDto> MapEntityToRead(Student entity) =>
        Task.FromResult(
            new StudentReadDto(
                entity.Username,
                entity.Name,
                entity.Department,
                entity.Year,
                entity.Semester,
                entity.Advisor.Username));
}