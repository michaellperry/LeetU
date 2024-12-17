using LeetU.Models;
using LeetU.Services.Projections;
using System.Globalization;

namespace LeetU.Services.Mappers
{
    public static class StudentMapper
    {
        public static Student ToStudent(StudentProjection entity)
        {
            return new Student()
            {
                Id = entity.Id,
                Name = entity.Name,
                Surname = entity.Surname,
                DateOfBirth = DateTime.ParseExact(entity.DateOfBirth, "MM/dd/yyyy", CultureInfo.InvariantCulture),
                Sex = (Sex)entity.Sex,
                Address = new Address()
                {
                    Id = entity.Address.Id,
                    AddressLine1 = entity.Address.AddressLine1,
                    AddressLine2 = entity.Address.AddressLine2,
                    AddressLine3 = entity.Address.AddressLine3,
                    Town = entity.Address.Town,
                    County = entity.Address.County,
                    PostCode = entity.Address.PostCode
                }
            };
        }

        public static StudentWithCourses ToStudentWithCourses(StudentWithCoursesProjection entity)
        {
            return new StudentWithCourses()
            {
                Id = entity.Id,
                Name = entity.Name,
                Surname = entity.Surname,
                DateOfBirth = DateTime.ParseExact(entity.DateOfBirth, "MM/dd/yyyy", CultureInfo.InvariantCulture),
                Sex = (Sex)entity.Sex,
                Address = new Address()
                {
                    Id = entity.Address.Id,
                    AddressLine1 = entity.Address.AddressLine1,
                    AddressLine2 = entity.Address.AddressLine2,
                    AddressLine3 = entity.Address.AddressLine3,
                    Town = entity.Address.Town,
                    County = entity.Address.County,
                    PostCode = entity.Address.PostCode
                },
                Courses = entity.Courses.Select(course => new Course()
                {
                    Id = course.Id,
                    Name = course.Name,
                    Description = course.Description ?? string.Empty,
                    StartDate = DateTime.Parse(course.StartDate ?? "01/01/1970")
                }).ToList()
            };
        }

        public static StudentProjection ToStudentProjection(Student student)
        {
            return new StudentProjection()
            {
                Id = student.Id,
                Name = student.Name,
                Surname = student.Surname,
                DateOfBirth = student.DateOfBirth.ToString("MM/dd/yyyy", CultureInfo.InvariantCulture),
                Sex = (int)student.Sex,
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
            };
        }
    }
}
