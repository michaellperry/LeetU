using LeetU.Models;

namespace LeetU.Services.Interfaces;

public interface IStudentCommands
{
    Task<int> UpdateStudentAsync(Student student);
    Task<int> SetStudentCourseAsync(long studentId, long courseId);
}
