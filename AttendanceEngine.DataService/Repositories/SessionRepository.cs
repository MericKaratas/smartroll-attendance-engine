using AttendanceEngine.DataService.Data;
using AttendanceEngine.DataService.Repositories.Common;
using AttendanceEngine.DataService.Repositories.Interfaces;
using AttendanceEngine.Entities.DbSet.Schedule;
using Microsoft.Extensions.Logging;

namespace AttendanceEngine.DataService.Repositories;

public class SessionRepository(AttendanceContext context, ILogger logger)
    : RepositoryBase<Guid, Session>(context, logger), ISessionRepository;
