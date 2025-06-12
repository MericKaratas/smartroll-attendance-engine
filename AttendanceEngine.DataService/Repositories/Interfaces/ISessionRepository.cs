using AttendanceEngine.DataService.Repositories.Common;
using AttendanceEngine.Entities.DbSet.Schedule;

namespace AttendanceEngine.DataService.Repositories.Interfaces;

public interface ISessionRepository : IRepository<Guid, Session>;