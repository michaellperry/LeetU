using LeetU.Models;

namespace LeetU.Services.Interfaces;

public interface IStudentQueries
{
    Task<IEnumerable<Student>> GetStudents(params long[] studentIds);
    Task<IEnumerable<StudentWithCourses>> GetStudentsWithCourses(params long[] studentIds);
}
