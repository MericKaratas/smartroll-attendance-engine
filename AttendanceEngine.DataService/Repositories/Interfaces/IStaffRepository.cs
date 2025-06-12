using AttendanceEngine.DataService.Repositories.Common;
using AttendanceEngine.Entities.DbSet.Users;

namespace AttendanceEngine.DataService.Repositories.Interfaces;

public interface IStaffRepository : IRepository<string, Staff>;