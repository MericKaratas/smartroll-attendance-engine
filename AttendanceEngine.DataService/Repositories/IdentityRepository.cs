using AttendanceEngine.DataService.Data;
using AttendanceEngine.DataService.Repositories.Common;
using AttendanceEngine.DataService.Repositories.Interfaces;
using AttendanceEngine.Entities.DbSet.Identity;
using Microsoft.Extensions.Logging;

namespace AttendanceEngine.DataService.Repositories;

public class IdentityRepository(AttendanceContext context, ILogger logger) : RepositoryBase<Guid, Identity>(context, logger), IIdentityRepository;