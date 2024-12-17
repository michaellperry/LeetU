using LeetU.Models;
using LeetU.Services.Interfaces;
using LeetU.Services.Mappers;
using Microsoft.AspNetCore.Mvc;

namespace LeetU.Controllers;

/// <summary>
/// The course controller. All controllers should have MINIMAL code (why do you think minimal apis exist). We take the request and then just perform an action on the service
/// Having minimal code reduces the need to test logic in these controllers, which is pretty tricky.
/// We COULD use MediatR pattern here, but in this example we are just keeping things simple. Google MediatR if you're curious
/// </summary>
[ApiController]
[Route("course")]
public class CourseWriteController : ControllerBase
{
    private readonly ICourseCommands _courseCommands;

    public CourseWriteController(ICourseCommands courseCommands)
    {
        _courseCommands = courseCommands;
    }

    [Route("")]
    [HttpPost]
    public async Task<IActionResult> SetCourse([FromBody] Course course)
    {
        var courseProjection = CourseMapper.MapToCourseProjection(course);
        var rowsAffected = await _courseCommands.SetCourseAsync(courseProjection);

        if (rowsAffected > 0)
            return new OkResult();

        throw new Exception("There was an error creating the course");
    }

    [Route("{courseId}")]
    [HttpPut]
    public async Task<IActionResult> UpdateCourse([FromRoute] long courseId, [FromBody] Course course)
    {
        course.Id = courseId;
        var courseProjection = CourseMapper.MapToCourseProjection(course);
        var courseFound = await _courseCommands.UpdateCourseAsync(courseProjection);

        if (!courseFound)
            return NotFound();

        return Ok();
    }

    [Route("{courseId}")]
    [HttpDelete]
    public async Task<IActionResult> DeleteCourse([FromRoute] long courseId)
    {
        var courseFound = await _courseCommands.DeleteCourseAsync(courseId);

        if (!courseFound)
            return NotFound();

        return Ok();
    }
}