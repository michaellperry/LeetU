namespace LeetU.Models
{
    /// <summary>
    /// Extended StudentTestGrade model that includes related entities for comprehensive API responses.
    /// </summary>
    public class StudentTestGradeWithDetails : StudentTestGrade
    {
        public Student? Student { get; set; }
        public Course? Course { get; set; }
        public Test? Test { get; set; }
    }
}
