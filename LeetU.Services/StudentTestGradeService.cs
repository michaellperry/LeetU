using LeetU.Data.Interfaces;
using LeetU.Models;
using LeetU.Services.Interfaces;
using LeetU.Services.Mappers;

namespace LeetU.Services;

/// <summary>
/// The student test grade service. Contains the BUSINESS LOGIC for anything to do with student test grades.
/// This includes marshalling the data access for controllers to the data layer.
/// We use mappers to map Entities to Models and vice versa. We do not send entities over the wire, we always transform them to models
/// </summary>
public class StudentTestGradeService : IStudentTestGradeService
{
    private readonly IStudentTestGradeRepositoryCrud _studentTestGradeRepository;

    public StudentTestGradeService(IStudentTestGradeRepositoryCrud studentTestGradeRepository)
    {
        _studentTestGradeRepository = studentTestGradeRepository;
    }

    public Task<IEnumerable<StudentTestGrade>> GetStudentTestGradesAsync(params long[] gradeIds)
    {
        var grades = _studentTestGradeRepository.Get(g => gradeIds.Any(id => g.Id == id) || gradeIds.Length == 0);

        return Task.FromResult(grades.Select(EntityToModel.CreateStudentTestGradeFromEntity));
    }

    public Task<IEnumerable<StudentTestGrade>> GetGradesByStudentCourseIdAsync(long studentCourseId)
    {
        var grades = _studentTestGradeRepository.Get(g => g.StudentCourseId == studentCourseId);

        return Task.FromResult(grades.Select(EntityToModel.CreateStudentTestGradeFromEntity));
    }

    public Task<IEnumerable<StudentTestGrade>> GetGradesByTestIdAsync(long testId)
    {
        var grades = _studentTestGradeRepository.Get(g => g.TestId == testId);

        return Task.FromResult(grades.Select(EntityToModel.CreateStudentTestGradeFromEntity));
    }

    public Task<StudentTestGrade?> GetGradeByStudentCourseAndTestAsync(long studentCourseId, long testId)
    {
        var grade = _studentTestGradeRepository.Get(g => g.StudentCourseId == studentCourseId && g.TestId == testId).FirstOrDefault();

        return Task.FromResult(grade != null ? EntityToModel.CreateStudentTestGradeFromEntity(grade) : null);
    }

    public async Task<int> SetStudentTestGradeAsync(StudentTestGrade grade)
    {
        var entity = ModelToEntity.CreateEntityFromStudentTestGrade(grade);
        await _studentTestGradeRepository.InsertAsync(entity);
        var rowsAffected = await _studentTestGradeRepository.SaveChangesAsync();
        return rowsAffected;
    }

    public async Task<bool> UpdateStudentTestGradeAsync(StudentTestGrade grade)
    {
        var existingEntity = _studentTestGradeRepository.Get(g => g.Id == grade.Id).FirstOrDefault();

        if (existingEntity == null)
            return false;

        var updatedEntity = ModelToEntity.UpdateEntityFromStudentTestGrade(existingEntity, grade);
        _studentTestGradeRepository.Update(updatedEntity);
        var rowsAffected = await _studentTestGradeRepository.SaveChangesAsync();
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteStudentTestGradeAsync(long gradeId)
    {
        var existingEntity = _studentTestGradeRepository.Get(g => g.Id == gradeId).FirstOrDefault();

        if (existingEntity == null)
            return false;

        _studentTestGradeRepository.Delete(existingEntity);
        var rowsAffected = await _studentTestGradeRepository.SaveChangesAsync();
        return rowsAffected > 0;
    }
}
