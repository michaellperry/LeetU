using LeetU.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LeetU.Controllers;

/// <summary>
/// The student read controller. All controllers should have MINIMAL code (why do you think minimal apis exist). We take the request and then just perform an action on the service
/// Having minimal code reduces the need to test logic in these controllers, which is pretty tricky.
/// We COULD use MediatR pattern here, but in this example we are just keeping things simple. Google MediatR if you're curious
/// </summary>
[ApiController]
[Route("student")]
public class StudentReadController : ControllerBase
{
    private readonly IStudentQueries _studentQueryService;

    public StudentReadController(IStudentQueries studentQueryService)
    {
        _studentQueryService = studentQueryService;
    }

    [Route("{studentId}")]
    [HttpGet]
    public async Task<IActionResult> GetStudent([FromRoute] long studentId)
    {
        var students = await _studentQueryService.GetStudents(studentId);
        var student = students.FirstOrDefault();

        return student == null ? new NotFoundResult() : new OkObjectResult(student);
    }

    [Route("")]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var students = await _studentQueryService.GetStudents();
        return new OkObjectResult(students);
    }

    [Route("{studentId}/course")]
    [HttpGet]
    public async Task<IActionResult> GetStudentWithCourses([FromRoute] long studentId)
    {
        var students = await _studentQueryService.GetStudentsWithCourses(studentId);
        return !students.Any() ? new NotFoundResult() : new OkObjectResult(students.FirstOrDefault());
    }
}
