using AttendanceEngine.DataService.Data;
using AttendanceEngine.Entities.DbSet.Users;
using AttendanceEngine.Services.Dtos.Staff;
using AttendanceEngine.Services.Services.Common;
using AttendanceEngine.Services.Services.Interfaces;

namespace AttendanceEngine.Services.Services;

public class StaffService(IUnitOfWork unitOfWork)
    : CrudServiceBase<string, Staff, StaffCreateDto, StaffUpdateDto, StaffReadDto>(
            unitOfWork,
            unitOfWork.Staffs,
            MapCreateToEntity,
            MapUpdateToEntity,
            MapEntityToRead)
        , IStaffService
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    private const string UsernameExistsMessage = "Username already exists.";

    public override async Task<ServiceResult<StaffReadDto>> CreateAsync(StaffCreateDto dto)
    {
        var usernameInUse = await _unitOfWork.Users.IsExist(dto.Username);
        if (usernameInUse)
            return ServiceResult<StaffReadDto>.Conflict(UsernameExistsMessage);

        return await base.CreateAsync(dto);
    }

    private static Task<Staff> MapCreateToEntity(StaffCreateDto dto) =>
        Task.FromResult(new Staff
        {
            Username = dto.Username,
            Name = dto.Name,
            Title = dto.Title,
            Role = dto.Role,
            Office = dto.Office,
            IsAdmin = dto.IsAdmin
        });

    private static Task<Staff> MapUpdateToEntity(StaffUpdateDto dto, Staff entity)
    {
        entity.Name = dto.Name;
        entity.Title = dto.Title;
        entity.Role = dto.Role;
        entity.Office = dto.Office;
        entity.IsAdmin = dto.IsAdmin;
        return Task.FromResult(entity);
    }

    private static Task<StaffReadDto> MapEntityToRead(Staff entity) =>
        Task.FromResult(
            new StaffReadDto(
                entity.Username,
                entity.Name,
                entity.Title,
                entity.Role,
                entity.Office,
                entity.IsAdmin));
}