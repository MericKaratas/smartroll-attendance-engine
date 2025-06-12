using AttendanceEngine.DataService.Data;
using AttendanceEngine.DataService.Repositories.Common;
using AttendanceEngine.DataService.Repositories.Interfaces;
using AttendanceEngine.Entities.DbSet.Identity;
using Microsoft.Extensions.Logging;

namespace AttendanceEngine.DataService.Repositories;

public class IdentificationRepository(AttendanceContext context, ILogger logger) : RepositoryBase<Guid, Identification>(context, logger), IIdentificationRepository;