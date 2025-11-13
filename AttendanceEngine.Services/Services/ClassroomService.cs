using AttendanceEngine.DataService.Data;
using AttendanceEngine.Entities.DbSet.Academic;
using AttendanceEngine.Services.Dtos.Classroom;
using AttendanceEngine.Services.Services.Common;
using AttendanceEngine.Services.Services.Interfaces;

namespace AttendanceEngine.Services.Services;

public class ClassroomService(IUnitOfWork unitOfWork) 
    : CrudServiceBase<Guid, Classroom, ClassroomCreateDto, ClassroomUpdateDto, ClassroomReadDto>(
        unitOfWork,
        unitOfWork.Classrooms,
        MapCreateToEntity, 
        MapUpdateToEntity,
        MapEntityToRead), 
        IClassroomService
{
    private static Task<Classroom> MapCreateToEntity(ClassroomCreateDto dto) =>
        Task.FromResult(new Classroom
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Location = dto.Location
        });

    private static Task<Classroom> MapUpdateToEntity(ClassroomUpdateDto dto, Classroom entity)
    {
        entity.Name = dto.Name;
        entity.Location = dto.Location;
        return Task.FromResult(entity);
    }

    private static Task<ClassroomReadDto> MapEntityToRead(Classroom entity) =>
        Task.FromResult(new ClassroomReadDto
        {
            Id = entity.Id,
            Name = entity.Name,
            Location = entity.Location
        });
}