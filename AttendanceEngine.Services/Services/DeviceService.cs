using AttendanceEngine.DataService.Repositories.Common;
using AttendanceEngine.Entities.DbSet.Device;
using AttendanceEngine.Services.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace AttendanceEngine.Services.Services;

public class DeviceService(IUnitOfWork unitOfWork, IMemoryCache cache) : IDeviceService
{
    private readonly TimeSpan _expirationSpan = TimeSpan.FromHours(1);

    public DateTime RegisterMobile(string username, Guid marker)
    {
        var entryOptions = new MemoryCacheEntryOptions()
            .SetAbsoluteExpiration(_expirationSpan);

        var now = DateTime.UtcNow;
        
        cache.Set(marker, username, entryOptions);


        return now.Add(_expirationSpan);
    }

    public bool IsDetected(Guid marker)
    {
        return GetOwner(marker) != null;
    }

    public string? GetOwner(Guid marker)
    {
        return cache.Get<string>(marker);
    }

    public async Task<(bool Status, string Message)> RegisterScanner(Guid marker, Guid classroomId)
    {
        var exists = await unitOfWork.Devices.IsExist(marker);
        if (exists) return (false, "Device is already registered");
        
        var classroom = await unitOfWork.Classrooms.GetByKey(classroomId);
        if(classroom == null) return (false, "Classroom not found");

        var device = new Device
        {
            Marker = marker,
            Classroom = classroom,
            RegisteredAt = DateTime.UtcNow
        };

        await unitOfWork.Devices.Add(device);
        var result = await unitOfWork.CommitAsync();

        if (result) return (true, "Registered scanner successfully");

        return (false, "Failed to register scanner");
    }

    public async Task<(bool Status, string Message, Guid? classroomId)> GetScannerClassroom(Guid marker)
    {
        var device = await unitOfWork.Devices.Table
            .Include(d => d.Classroom)
            .Where(d => d.Marker == marker)
            .FirstOrDefaultAsync();
        
        if(device == null) return (false, "Device is not registered", null);
        
        return (true, "Successfully retrieved classroom", device.Classroom.Id);
    }

    public async Task<(bool Status, string Message)> RemoveScanner(Guid marker)
    {
        var exists = await unitOfWork.Devices.IsExist(marker);
        if (!exists) return (false, "Device is not registered");

        await unitOfWork.Devices.Delete(marker);

        var result = await unitOfWork.CommitAsync();
        if (result) return (true, "Removed scanner successfully");

        return (false, "Failed to remove scanner");
    }
}