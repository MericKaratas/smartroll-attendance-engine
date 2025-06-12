using AttendanceEngine.DataService.Repositories.Common;
using AttendanceEngine.Entities.DbSet.Academic;

namespace AttendanceEngine.DataService.Repositories.Interfaces;

public interface IClassroomRepository : IRepository<Guid, Classroom>;