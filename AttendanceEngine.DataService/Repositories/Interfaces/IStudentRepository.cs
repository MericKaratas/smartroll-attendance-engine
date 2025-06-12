using AttendanceEngine.DataService.Repositories.Common;
using AttendanceEngine.Entities.DbSet.Users;

namespace AttendanceEngine.DataService.Repositories.Interfaces;

public interface IStudentRepository : IRepository<string, Student>
{
    Task<Student?> GetByStudentNumber(string studentNumber);
}