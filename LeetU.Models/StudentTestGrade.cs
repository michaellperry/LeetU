namespace LeetU.Models;

/// <summary>
/// Represents the grade a student received on a specific test.
/// </summary>
public class StudentTestGrade
{
    public long Id { get; set; }
    public long StudentCourseId { get; set; }
    public long TestId { get; set; }
    
    /// <summary>
    /// The grade received on the test. Typically between 0 and 100, but can exceed 100 with extra marks.
    /// </summary>
    public decimal Grade { get; set; }
}
