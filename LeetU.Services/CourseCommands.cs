using LeetU.Data.Interfaces;
using LeetU.Models;
using LeetU.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LeetU.Services;

/// <summary>
/// The course commands. Contains the BUSINESS LOGIC for anything to that changes courses.
/// We fetch the entity graph, validate inputs, modify the graph, and save changes.
/// </summary>
public class CourseCommands : ICourseCommands
{
    private readonly IWritableRepository _repository;

    public CourseCommands(IWritableRepository repository)
    {
        _repository = repository;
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