using AttendanceEngine.DataService.Repositories.Common;
using AttendanceEngine.Entities.DbSet.Identity;

namespace AttendanceEngine.DataService.Repositories.Interfaces;

public interface IIdentificationRepository : IRepository<Guid, Identification>
{
    
}