using LeetU.Services.Exceptions;
using LeetU.Services.Interfaces;
using LeetU.Services.Mappers;
using Microsoft.AspNetCore.Mvc;

namespace LeetU.Controllers;

/// <summary>
/// The student write controller. All controllers should have MINIMAL code (why do you think minimal apis exist). We take the request and then just perform an action on the service
/// Having minimal code reduces the need to test logic in these controllers, which is pretty tricky.
/// We COULD use MediatR pattern here, but in this example we are just keeping things simple. Google MediatR if you're curious
/// </summary>
[ApiController]
[Route("student")]
public class StudentWriteController : ControllerBase
{
    private readonly IStudentCommands _studentCommandService;

    public StudentWriteController(IStudentCommands studentCommandService)
    {
        _studentCommandService = studentCommandService;
    }

    [Route("{studentId}")]
    [HttpPut]
    public async Task<IActionResult> UpdateStudent([FromRoute] long studentId, [FromBody] Models.Student student)
    {
        student.Id = studentId;
        var studentProjection = StudentMapper.ToStudentProjection(student);
        var rowsAffected = await _studentCommandService.UpdateStudentAsync(studentProjection);
        return rowsAffected == 0 ? new NotFoundResult() : new OkResult();
    }

    [Route("{studentId}/course/{courseId}")]
    [HttpPost]
    public async Task<IActionResult> SetStudentCourse([FromRoute] long studentId, [FromRoute] long courseId)
    {
        try
        {
            await _studentCommandService.SetStudentCourseAsync(studentId, courseId);
        }
        catch (EntityNotFoundException e)
        {
            return new NotFoundObjectResult(e.Message);
        }
        
        return new OkResult();
    }
}
