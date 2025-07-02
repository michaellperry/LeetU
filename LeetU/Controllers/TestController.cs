using LeetU.Models;
using LeetU.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LeetU.Controllers;

/// <summary>
/// The test controller. Handles HTTP requests for test operations.
/// All controllers should have MINIMAL code. We take the request and then just perform an action on the service.
/// </summary>
[ApiController]
[Route("test")]
public class TestController : ControllerBase
{
    private readonly ITestService _testService;

    public TestController(ITestService testService)
    {
        _testService = testService;
    }

    [Route("")]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var tests = await _testService.GetTestsAsync();
        return new OkObjectResult(tests);
    }

    [Route("{testId}")]
    [HttpGet]
    public async Task<IActionResult> GetTest([FromRoute] long testId)
    {
        var tests = await _testService.GetTestsAsync(testId);
        var test = tests.FirstOrDefault();

        return test == null ? new NotFoundResult() : new OkObjectResult(test);
    }

    [Route("course/{courseId}")]
    [HttpGet]
    public async Task<IActionResult> GetTestsByCourse([FromRoute] long courseId)
    {
        var tests = await _testService.GetTestsByCourseIdAsync(courseId);
        return new OkObjectResult(tests);
    }

    [Route("")]
    [HttpPost]
    public async Task<IActionResult> SetTest([FromBody] Test test)
    {
        var rowsAffected = await _testService.SetTestAsync(test);

        if (rowsAffected > 0)
            return new OkResult();

        throw new Exception("There was an error creating the test");
    }

    [Route("{testId}")]
    [HttpPut]
    public async Task<IActionResult> UpdateTest([FromRoute] long testId, [FromBody] Test test)
    {
        test.Id = testId;
        var testFound = await _testService.UpdateTestAsync(test);

        if (!testFound)
            return NotFound();

        return Ok();
    }

    [Route("{testId}")]
    [HttpDelete]
    public async Task<IActionResult> DeleteTest([FromRoute] long testId)
    {
        var testFound = await _testService.DeleteTestAsync(testId);

        if (!testFound)
            return NotFound();

        return Ok();
    }
}
