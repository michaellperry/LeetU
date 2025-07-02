using LeetU.Models;

namespace LeetU.Services.Interfaces;

public interface ITestService
{
    Task<IEnumerable<Test>> GetTestsAsync(params long[] testIds);
    Task<IEnumerable<Test>> GetTestsByCourseIdAsync(long courseId);
    Task<int> SetTestAsync(Test test);
    Task<bool> UpdateTestAsync(Test test);
    Task<bool> DeleteTestAsync(long testId);
}
