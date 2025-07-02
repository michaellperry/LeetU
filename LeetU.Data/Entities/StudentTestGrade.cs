namespace LeetU.Data.Entities
{
    /// <summary>
    /// An entity representing the grade a student received on a specific test.
    /// Represents a row in the database.
    /// </summary>
    public partial class StudentTestGrade
    {
        public long Id { get; set; }
        public long StudentCourseId { get; set; }
        public long TestId { get; set; }
        public decimal Grade { get; set; }

        public virtual StudentCourse StudentCourse { get; set; } = null!;
        public virtual Test Test { get; set; } = null!;
    }
}
