using LeetU.Models;
using LeetU.Services.Projections;

namespace LeetU.Services.Mappers
{
    public static class CourseMapper
    {
        public static Course MapToCourse(CourseProjection entity)
        {
            return new Course
            {
                Id = entity.Id,
                Name = entity.Name,
                Description = entity.Description ?? string.Empty,
                StartDate = DateTime.Parse(entity.StartDate ?? "01/01/1970")
            };
        }

        public static CourseProjection MapToCourseProjection(Course course)
        {
            return new CourseProjection
            {
                Id = course.Id,
                Name = course.Name,
                Description = course.Description,
                StartDate = course.StartDate.ToShortDateString()
            };
        }
    }
}
