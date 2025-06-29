using LeetU.Services.Interfaces;
using LeetU.Services.Mappers;
using Microsoft.AspNetCore.Mvc;

namespace LeetU.Controllers;

/// <summary>
/// The course getters. All controllers should have MINIMAL code (why do you think minimal apis exist). We take the request and then just perform the queries
/// Having minimal code reduces the need to test logic in these controllers, which is pretty tricky.
/// We COULD use MediatR pattern here, but in this example we are just keeping things simple. Google MediatR if you're curious
/// </summary>
[ApiController]
[Route("course")]
public class CourseReadController : ControllerBase
{
    private readonly ICourseQueries _courseQueries;

    public CourseReadController(ICourseQueries courseQueries)
    {
        _courseQueries = courseQueries;
    }

    [Route("")]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var courseProjections = await _courseQueries.GetAllCourses();
        var courses = courseProjections.Select(CourseMapper.MapToCourse);
        return new OkObjectResult(courses);
    }

    [Route("{courseId}")]
    [HttpGet]
    public async Task<IActionResult> GetCourse([FromRoute] long courseId)
    {
        var courseProjections = await _courseQueries.GetCourse(courseId);
        var course = courseProjections.Select(CourseMapper.MapToCourse).FirstOrDefault();

        return course == null ? new NotFoundResult() : new OkObjectResult(course);
    }
}
