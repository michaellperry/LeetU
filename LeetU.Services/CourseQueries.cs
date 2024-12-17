using LeetU.Data.Interfaces;
using LeetU.Models;
using LeetU.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LeetU.Services;

/// <summary>
/// The course queries. Contains the BUSINESS LOGIC for anything that fetches courses. This includes marshalling the data access for controllers to the data layer.
/// We use projections to fetch only the data we need from the database. Then we convert the projection to a model.
/// We do not send entities over the wire, we always transform them to models
/// </summary>
public class CourseQueries : ICourseQueries
{
    private readonly IReadableRepository _repository;

    public CourseQueries(IReadableRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Course>> GetCourses(params long[] courseIds)
    {
        // Fetch projection
        var coursesSpec =
            from course in _repository.Set<Data.Entities.Course>()
            where courseIds.Any(id => course.Id == id) || courseIds.Length == 0
            select new
            {
                course.Id,
                course.Name,
                course.Description,
                course.StartDate
            };
        var courses = await coursesSpec.ToListAsync();

        // Validate inputs occurs in the controller

        // Transform projection
        return courses.Select(entity => new Course()
        {
            Id = entity.Id,
            Name = entity.Name,
            Description = entity.Description ?? string.Empty,
            StartDate = DateTime.Parse(entity.StartDate ?? "01/01/1970")
        });
    }
}
