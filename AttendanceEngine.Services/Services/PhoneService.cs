using AttendanceEngine.DataService.Data;
using AttendanceEngine.Entities.DbSet.Device;
using AttendanceEngine.Services.Dtos.Phone;
using AttendanceEngine.Services.Services.Common;
using AttendanceEngine.Services.Services.Interfaces;

namespace AttendanceEngine.Services.Services;

public class PhoneService(
    IUnitOfWork unitOfWork
) : CrudServiceBase<Guid, Phone, PhoneCreateDto, PhoneUpdateDto, PhoneReadDto>(
        unitOfWork,
        unitOfWork.Phones,
        dto => MapCreateToEntity(unitOfWork, dto),
        (dto, entity) => MapUpdateToEntity(unitOfWork, dto, entity),
        entity => Task.FromResult(new PhoneReadDto(
            entity.Id,
            entity.MacAddress,
            entity.User.Username,
            entity.RegisteredAt
        ))
    ),
    IPhoneService
{
    private const string UserNotFoundMessage = "User not found.";

    private static async Task<Phone> MapCreateToEntity(IUnitOfWork unitOfWork, PhoneCreateDto dto)
    {
        var user = await unitOfWork.Users.GetByKey(dto.Username)
                   ?? throw new InvalidOperationException(UserNotFoundMessage);

        return new Phone
        {
            Id = Guid.NewGuid(),
            MacAddress = dto.MacAddress,
            RegisteredAt = DateTime.UtcNow,
            User = user
        };
    }

    private static async Task<Phone> MapUpdateToEntity(IUnitOfWork unitOfWork, PhoneUpdateDto dto, Phone entity)
    {
        var user = await unitOfWork.Users.GetByKey(dto.Username)
                   ?? throw new InvalidOperationException(UserNotFoundMessage);

        entity.MacAddress = dto.MacAddress;
        entity.RegisteredAt = DateTime.UtcNow;
        entity.User = user;

        return entity;
    }
}