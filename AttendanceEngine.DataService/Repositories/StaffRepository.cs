using AttendanceEngine.DataService.Data;
using AttendanceEngine.DataService.Repositories.Common;
using AttendanceEngine.DataService.Repositories.Interfaces;
using AttendanceEngine.Entities.DbSet.Users;
using Microsoft.Extensions.Logging;

namespace AttendanceEngine.DataService.Repositories;

public class StaffRepository(AttendanceContext context, ILogger logger) : RepositoryBase<string, Staff>(context, logger), IStaffRepository;