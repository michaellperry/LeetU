using LeetU.Services.Projections;

namespace LeetU.Services.Interfaces;

public interface ICourseQueries
{
    Task<IEnumerable<CourseProjection>> GetCourses(params long[] courseIds);
}
