namespace LeetU.Services.Projections;

public static class StudentProjectionExtensions
{
    public static IQueryable<StudentProjection> AsStudentProjections(this IQueryable<Data.Entities.Student> students)
    {
        return students.Select(student => new StudentProjection()
        {
            Id = student.Id,
            Name = student.Name,
            Surname = student.Surname,
            DateOfBirth = student.DateOfBirth,
            Sex = student.Sex,
            Address = new AddressProjection()
            {
                Id = student.Address.Id,
                AddressLine1 = student.Address.AddressLine1,
                AddressLine2 = student.Address.AddressLine2,
                AddressLine3 = student.Address.AddressLine3,
                Town = student.Address.Town,
                County = student.Address.County,
                PostCode = student.Address.PostCode
            }
        });
    }

    public static IQueryable<StudentWithCoursesProjection> AsStudentWithCoursesProjections(this IQueryable<Data.Entities.Student> students)
    {
        return students.Select(student => new StudentWithCoursesProjection()
        {
            Id = student.Id,
            Name = student.Name,
            Surname = student.Surname,
            DateOfBirth = student.DateOfBirth,
            Sex = student.Sex,
            Address = new AddressProjection()
            {
                Id = student.Address.Id,
                AddressLine1 = student.Address.AddressLine1,
                AddressLine2 = student.Address.AddressLine2,
                AddressLine3 = student.Address.AddressLine3,
                Town = student.Address.Town,
                County = student.Address.County,
                PostCode = student.Address.PostCode
            },
            Courses = student.StudentCourses.Select(sc => new CourseProjection()
            {
                Id = sc.Course.Id,
                Name = sc.Course.Name,
                Description = sc.Course.Description,
                StartDate = sc.Course.StartDate
            }).ToList()
        });
    }
}
