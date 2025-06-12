using AttendanceEngine.DataService.Repositories.Common;
using AttendanceEngine.Entities.DbSet.Academic;
using AttendanceEngine.Services.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AttendanceEngine.Services.Services;

public class CourseService(IUnitOfWork unitOfWork) : ICourseService
{
    public async Task<(bool Status, string Message)> CreateCourse(string name, string code)
    {
        var course = new Course();
        await unitOfWork.Courses.Add(course);
        var result = await unitOfWork.CommitAsync();
        return result ? (true, "Successfully created course entry") : (false, "Failed to create course");
    }

    public async Task<(bool Status, string Message)> DeleteCourse(Guid courseId)
    {
        await unitOfWork.Courses.Delete(courseId);
        
        var result = await unitOfWork.CommitAsync();
        return !result ? (false, "Failed to delete course") : (true, "Course deleted successfully");
    }

    public async Task<(bool Status, string Message, Course? Course)> GetCourse(Guid courseId)
    {
        var course = await unitOfWork.Courses.GetByKey(courseId);
        
        if(course == null) return (false, "Course not found", null);
        return (true, "Successfully retrieved course", course);
    }

    public async Task<(bool Status, string Message, Course[] Courses)> GetCourses()
    {
        var courses = await unitOfWork.Courses.All();
        return (true, "Successfully retrieved courses", courses.ToArray());
    }

    public async Task<(bool Status, string Message)> AddStudent(Guid courseId, string username)
    {
        var course = await unitOfWork.Courses.Table
            .Include(c => c.Students)
            .FirstOrDefaultAsync(c => c.Id == courseId);
        
        if(course == null) return (false, "Course not found");
        
        var student = await unitOfWork.Students.GetByKey(username);
        if(student == null) return (false, "Student not found");
        
        course.Students.Add(student);
        await unitOfWork.Courses.Update(course);
        var result = await unitOfWork.CommitAsync();
        return result ? (true, "Successfully added student to course") : (false, "Failed to add student to course");
    }
}