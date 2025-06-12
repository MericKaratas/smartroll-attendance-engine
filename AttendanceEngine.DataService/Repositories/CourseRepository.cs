using AttendanceEngine.DataService.Data;
using AttendanceEngine.DataService.Repositories.Common;
using AttendanceEngine.DataService.Repositories.Interfaces;
using AttendanceEngine.Entities.DbSet.Academic;
using Microsoft.Extensions.Logging;

namespace AttendanceEngine.DataService.Repositories;

public class CourseRepository(AttendanceContext context, ILogger logger) : RepositoryBase<Guid, Course>(context, logger), ICourseRepository;