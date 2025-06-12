using AttendanceEngine.Entities.DbSet.Academic;

namespace AttendanceEngine.Services.Services.Interfaces;

public interface ICourseService
{
    Task<(bool Status, string Message)> CreateCourse(string name, string code);
    
    Task<(bool Status, string Message)> DeleteCourse(Guid courseId);
    
    Task<(bool Status, string Message, Course? Course)> GetCourse(Guid courseId);
    
    Task<(bool Status, string Message, Course[] Courses)> GetCourses();

    Task<(bool Status, string Message)> AddStudent(Guid courseId, string username);
}