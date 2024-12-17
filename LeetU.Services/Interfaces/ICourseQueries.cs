using LeetU.Models;

namespace LeetU.Services.Interfaces;

public interface ICourseQueries
{
    Task<IEnumerable<Course>> GetCourses(params long[] courseIds);
}
