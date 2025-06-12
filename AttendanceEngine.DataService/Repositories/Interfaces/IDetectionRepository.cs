using AttendanceEngine.DataService.Repositories.Common;
using AttendanceEngine.Entities.DbSet.Device;

namespace AttendanceEngine.DataService.Repositories.Interfaces;

public interface IDetectionRepository : IRepository<Guid, Detection>
{
    
}