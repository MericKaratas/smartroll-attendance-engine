using AttendanceEngine.DataService.Data;
using AttendanceEngine.DataService.Repositories.Common;
using AttendanceEngine.DataService.Repositories.Interfaces;
using AttendanceEngine.Entities.DbSet.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AttendanceEngine.DataService.Repositories;

public class StudentRepository(AttendanceContext context, ILogger logger)
    : RepositoryBase<string, Student>(context, logger), IStudentRepository
{
    public async Task<Student?> GetByStudentNumber(string studentNumber)
    {
        try
        {
            return await Table.FirstOrDefaultAsync(u => u.StudentNumber == studentNumber);

        }
        catch (Exception e)
        {
            Logger.LogError(e, "{Repository} Failed to get student by student number.", GetType().Name);
            throw;
        }
    }
}