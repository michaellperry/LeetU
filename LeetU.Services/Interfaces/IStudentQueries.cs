using LeetU.Services.Projections;

namespace LeetU.Services.Interfaces;

public interface IStudentQueries
{
    Task<IEnumerable<StudentProjection>> GetStudents(params long[] studentIds);
    Task<IEnumerable<StudentWithCoursesProjection>> GetStudentsWithCourses(params long[] studentIds);
}
