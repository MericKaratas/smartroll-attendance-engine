using AttendanceEngine.DataService.Data;
using AttendanceEngine.DataService.Repositories.Common;
using AttendanceEngine.DataService.Repositories.Interfaces;
using AttendanceEngine.Entities.DbSet.Device;
using Microsoft.Extensions.Logging;

namespace AttendanceEngine.DataService.Repositories;

public class DeviceRepository(AttendanceContext context, ILogger logger) : RepositoryBase<Guid, Device>(context, logger), IDeviceRepository;