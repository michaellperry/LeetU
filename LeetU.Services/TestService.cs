using LeetU.Data.Interfaces;
using LeetU.Models;
using LeetU.Services.Interfaces;
using LeetU.Services.Mappers;

namespace LeetU.Services;

/// <summary>
/// The test service. Contains the BUSINESS LOGIC for anything to do with tests. This includes marshalling the data access for controllers to the data layer.
/// We use mappers to map Entities to Models and vice versa. We do not send entities over the wire, we always transform them to models
/// </summary>
public class TestService : ITestService
{
    private readonly ITestRepositoryCrud _testRepository;

    public TestService(ITestRepositoryCrud testRepository)
    {
        _testRepository = testRepository;
    }

    public Task<IEnumerable<Test>> GetTestsAsync(params long[] testIds)
    {
        var tests = _testRepository.Get(t => testIds.Any(id => t.Id == id) || testIds.Length == 0);

        return Task.FromResult(tests.Select(EntityToModel.CreateTestFromEntity));
    }

    public Task<IEnumerable<Test>> GetTestsByCourseIdAsync(long courseId)
    {
        var tests = _testRepository.Get(t => t.CourseId == courseId);

        return Task.FromResult(tests.Select(EntityToModel.CreateTestFromEntity));
    }

    public async Task<int> SetTestAsync(Test test)
    {
        var entity = ModelToEntity.CreateEntityFromTest(test);
        await _testRepository.InsertAsync(entity);
        var rowsAffected = await _testRepository.SaveChangesAsync();
        return rowsAffected;
    }

    public async Task<bool> UpdateTestAsync(Test test)
    {
        var existingEntity = _testRepository.Get(t => t.Id == test.Id).FirstOrDefault();

        if (existingEntity == null)
            return false;

        var updatedEntity = ModelToEntity.UpdateEntityFromTest(existingEntity, test);
        _testRepository.Update(updatedEntity);
        var rowsAffected = await _testRepository.SaveChangesAsync();
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteTestAsync(long testId)
    {
        var existingEntity = _testRepository.Get(t => t.Id == testId).FirstOrDefault();

        if (existingEntity == null)
            return false;

        _testRepository.Delete(existingEntity);
        var rowsAffected = await _testRepository.SaveChangesAsync();
        return rowsAffected > 0;
    }
}
