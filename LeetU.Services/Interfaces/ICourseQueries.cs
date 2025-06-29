using LeetU.Services.Projections;

namespace LeetU.Services.Interfaces;

public interface ICourseQueries
{
    Task<IEnumerable<CourseProjection>> GetAllCourses();
    Task<IEnumerable<CourseProjection>> GetCourse(long courseId);
}
