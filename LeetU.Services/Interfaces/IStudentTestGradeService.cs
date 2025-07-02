using LeetU.Models;

namespace LeetU.Services.Interfaces;

public interface IStudentTestGradeService
{
    Task<IEnumerable<StudentTestGrade>> GetStudentTestGradesAsync(params long[] gradeIds);
    Task<IEnumerable<StudentTestGrade>> GetGradesByStudentCourseIdAsync(long studentCourseId);
    Task<IEnumerable<StudentTestGrade>> GetGradesByTestIdAsync(long testId);
    Task<StudentTestGrade?> GetGradeByStudentCourseAndTestAsync(long studentCourseId, long testId);
    Task<int> SetStudentTestGradeAsync(StudentTestGrade grade);
    Task<bool> UpdateStudentTestGradeAsync(StudentTestGrade grade);
    Task<bool> DeleteStudentTestGradeAsync(long gradeId);
}
