namespace LeetU.Services.Projections;

public class StudentWithCoursesProjection : StudentProjection
{
    public List<CourseProjection> Courses { get; set; } = new List<CourseProjection>();
}
