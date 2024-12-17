using LeetU.Services.Projections;

namespace LeetU.Services.Interfaces;

public interface IStudentCommands
{
    Task<int> UpdateStudentAsync(StudentProjection student);
    Task<int> SetStudentCourseAsync(long studentId, long courseId);
}
