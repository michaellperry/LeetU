using LeetU.Models;
using LeetU.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LeetU.Controllers;

/// <summary>
/// The student test grade controller. Handles HTTP requests for student test grade operations.
/// All controllers should have MINIMAL code. We take the request and then just perform an action on the service.
/// </summary>
[ApiController]
[Route("student-test-grade")]
public class StudentTestGradeController : ControllerBase
{
    private readonly IStudentTestGradeService _studentTestGradeService;

    public StudentTestGradeController(IStudentTestGradeService studentTestGradeService)
    {
        _studentTestGradeService = studentTestGradeService;
    }

    [Route("")]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var grades = await _studentTestGradeService.GetStudentTestGradesAsync();
        return new OkObjectResult(grades);
    }

    [Route("{gradeId}")]
    [HttpGet]
    public async Task<IActionResult> GetGrade([FromRoute] long gradeId)
    {
        var grades = await _studentTestGradeService.GetStudentTestGradesAsync(gradeId);
        var grade = grades.FirstOrDefault();

        return grade == null ? new NotFoundResult() : new OkObjectResult(grade);
    }

    [Route("student-course/{studentCourseId}")]
    [HttpGet]
    public async Task<IActionResult> GetGradesByStudentCourse([FromRoute] long studentCourseId)
    {
        var grades = await _studentTestGradeService.GetGradesByStudentCourseIdAsync(studentCourseId);
        return new OkObjectResult(grades);
    }

    [Route("test/{testId}")]
    [HttpGet]
    public async Task<IActionResult> GetGradesByTest([FromRoute] long testId)
    {
        var grades = await _studentTestGradeService.GetGradesByTestIdAsync(testId);
        return new OkObjectResult(grades);
    }

    [Route("student-course/{studentCourseId}/test/{testId}")]
    [HttpGet]
    public async Task<IActionResult> GetGradeByStudentCourseAndTest([FromRoute] long studentCourseId, [FromRoute] long testId)
    {
        var grade = await _studentTestGradeService.GetGradeByStudentCourseAndTestAsync(studentCourseId, testId);
        return grade == null ? new NotFoundResult() : new OkObjectResult(grade);
    }

    [Route("")]
    [HttpPost]
    public async Task<IActionResult> SetGrade([FromBody] StudentTestGrade grade)
    {
        var rowsAffected = await _studentTestGradeService.SetStudentTestGradeAsync(grade);

        if (rowsAffected > 0)
            return new OkResult();

        throw new Exception("There was an error creating the student test grade");
    }

    [Route("{gradeId}")]
    [HttpPut]
    public async Task<IActionResult> UpdateGrade([FromRoute] long gradeId, [FromBody] StudentTestGrade grade)
    {
        grade.Id = gradeId;
        var gradeFound = await _studentTestGradeService.UpdateStudentTestGradeAsync(grade);

        if (!gradeFound)
            return NotFound();

        return Ok();
    }

    [Route("{gradeId}")]
    [HttpDelete]
    public async Task<IActionResult> DeleteGrade([FromRoute] long gradeId)
    {
        var gradeFound = await _studentTestGradeService.DeleteStudentTestGradeAsync(gradeId);

        if (!gradeFound)
            return NotFound();

        return Ok();
    }
}
