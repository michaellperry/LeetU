namespace LeetU.Data.Entities
{
    /// <summary>
    /// An entity representing a test within a course. Represents a row in the database.
    /// </summary>
    public partial class Test
    {
        public long Id { get; set; }
        public string Name { get; set; } = null!;
        public DateTime DateAdministered { get; set; }
        public int GradePortion { get; set; }
        public long CourseId { get; set; }

        public virtual Course Course { get; set; } = null!;
    }
}
