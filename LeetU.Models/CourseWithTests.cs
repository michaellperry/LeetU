namespace LeetU.Models
{
    public class CourseWithTests : Course
    {
        public IEnumerable<Test>? Tests { get; set; }
    }
}
