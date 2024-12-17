using LeetU.Models;

namespace LeetU.Services.Interfaces;
public interface ICourseCommands
{
    Task<int> SetCourseAsync(Course course);
    Task<bool> UpdateCourseAsync(Course course);
    Task<bool> DeleteCourseAsync(long courseId);
}