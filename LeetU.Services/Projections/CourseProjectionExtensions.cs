namespace LeetU.Services.Projections;

public static class CourseProjectionExtensions
{
    public static IQueryable<CourseProjection> AsCourseProjections(this IQueryable<Data.Entities.Course> courses)
    {
        return courses.Select(course => new CourseProjection()
        {
            Id = course.Id,
            Name = course.Name,
            Description = course.Description,
            StartDate = course.StartDate
        });
    }
}