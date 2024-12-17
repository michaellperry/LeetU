using LeetU.Services.Projections;

namespace LeetU.Services.Interfaces;
public interface ICourseCommands
{
    Task<int> SetCourseAsync(CourseProjection course);
    Task<bool> UpdateCourseAsync(CourseProjection course);
    Task<bool> DeleteCourseAsync(long courseId);
}