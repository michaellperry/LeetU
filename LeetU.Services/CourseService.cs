using LeetU.Models;
using LeetU.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LeetU.Services;

/// <summary>
/// The course service. Contains the BUSINESS LOGIC for anything to do with courses. This includes marshalling the data access for controllers to the data layer.
/// We use projections to fetch only the data we need from the database. Then we convert the projection to a model.
/// We do not send entities over the wire, we always transform them to models
/// </summary>
public class CourseService : ICourseService
{
    private readonly IRepository _repository;

    public CourseService(IRepository repository)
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

    public async Task<int> SetCourseAsync(Course course)
    {
        // Fetch entity graph: not used for a top-level entity

        // Validate inputs: no graph against which to validate

        // Modify graph
        var courseEntity = new Data.Entities.Course()
        {
            //Id = course.Id,   Do not set the ID
            Name = course.Name,
            Description = course.Description,
            StartDate = course.StartDate.ToShortDateString()
        };
        _repository.Set<Data.Entities.Course>().Add(courseEntity);

        // Save changes
        var rowsAffected = await _repository.SaveChangesAsync();
        return rowsAffected;
    }
    
    public async Task<bool> UpdateCourseAsync(Course course)
    {
        // Fetch entity graph
        var courseSpec =
            from c in _repository.Set<Data.Entities.Course>()
            where c.Id == course.Id
            select c;
        var courseEntity = await courseSpec.FirstOrDefaultAsync();

        // Validate inputs
        if (courseEntity == null)
            return false;

        // Modify graph
        courseEntity.Name = course.Name;
        courseEntity.Description = course.Description;
        courseEntity.StartDate = course.StartDate.ToShortDateString();

        // Save changes
        await _repository.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteCourseAsync(long courseId)
    {
        // Fetch entity graph
        var courseSpec =
            from c in _repository.Set<Data.Entities.Course>()
            where c.Id == courseId
            select new
            {
                course = c,
                studentsEnrolled = c.StudentCourses.Any()
            };
        var result = await courseSpec.FirstOrDefaultAsync();

        // Validate inputs
        if (result == null)
            return false;
        if (result.studentsEnrolled)
            throw new Exception("Cannot delete a course that has students enrolled in it");

        // Modify graph
        _repository.Set<Data.Entities.Course>().Remove(result.course);

        // Save changes
        var rowsAffected = await _repository.SaveChangesAsync();
        return true;
    }
}