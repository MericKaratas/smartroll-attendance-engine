using AttendanceEngine.DataService.Data;
using AttendanceEngine.Entities.DbSet.Device;
using AttendanceEngine.Services.Dtos.Phone;
using AttendanceEngine.Services.Services.Common;
using AttendanceEngine.Services.Services.Interfaces;

namespace AttendanceEngine.Services.Services;

public class BroadcasterService(
    IUnitOfWork unitOfWork
) : CrudServiceBase<Guid, Broadcaster, BroadcasterCreateDto, BroadcasterUpdateDto, BroadcasterReadDto>(
        unitOfWork,
        unitOfWork.Broadcasters,
        dto => MapCreateToEntity(unitOfWork, dto),
        (dto, entity) => MapUpdateToEntity(unitOfWork, dto, entity),
        entity => Task.FromResult(new BroadcasterReadDto(
            entity.Id,
            entity.MacAddress,
            entity.Classroom?.Id,
            entity.RegisteredAt
        ))
    ),
    IBroadcasterService
{
    private const string ClassroomNotFoundMessage = "Classroom not found.";

    private static async Task<Broadcaster> MapCreateToEntity(IUnitOfWork unitOfWork, BroadcasterCreateDto dto)
    {
        var classroom = dto.ClassroomId is null
            ? null
            : await unitOfWork.Classrooms.GetByKey(dto.ClassroomId.Value)
              ?? throw new InvalidOperationException(ClassroomNotFoundMessage);

        return new Broadcaster
        {
            Id = Guid.NewGuid(),
            MacAddress = dto.MacAddress,
            RegisteredAt = DateTime.UtcNow,
            Classroom = classroom
        };
    }

    private static async Task<Broadcaster> MapUpdateToEntity(IUnitOfWork unitOfWork, BroadcasterUpdateDto dto, Broadcaster entity)
    {
        var classroom = dto.ClassroomId is null
            ? null
            : await unitOfWork.Classrooms.GetByKey(dto.ClassroomId.Value)
              ?? throw new InvalidOperationException(ClassroomNotFoundMessage);

        entity.MacAddress = dto.MacAddress;
        entity.RegisteredAt = DateTime.UtcNow;
        entity.Classroom = classroom;

        return entity;
    }
}