namespace LeetU.Models;

/// <summary>
/// Represents a test within a course.
/// </summary>
public class Test
{
    public long Id { get; set; }
    
    /// <summary>
    /// The name of the test (e.g., "Section 1 Review", "Semester Final")
    /// </summary>
    public string Name { get; set; } = null!;
    
    /// <summary>
    /// The date when the test was administered
    /// </summary>
    public DateTime DateAdministered { get; set; }
    
    /// <summary>
    /// The portion of the final grade that this test represents (positive integer).
    /// Example: If a course has 3 tests with portions 20, 30, and 50, they represent 
    /// 20%, 30%, and 50% of the final grade respectively.
    /// </summary>
    public int GradePortion { get; set; }
    
    public long CourseId { get; set; }
}
