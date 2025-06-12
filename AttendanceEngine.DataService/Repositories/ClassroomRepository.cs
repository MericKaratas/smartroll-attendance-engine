using AttendanceEngine.DataService.Data;
using AttendanceEngine.DataService.Repositories.Common;
using AttendanceEngine.DataService.Repositories.Interfaces;
using AttendanceEngine.Entities.DbSet.Academic;
using Microsoft.Extensions.Logging;

namespace AttendanceEngine.DataService.Repositories;

public class ClassroomRepository(AttendanceContext context, ILogger logger) : RepositoryBase<Guid, Classroom>(context, logger), IClassroomRepository;