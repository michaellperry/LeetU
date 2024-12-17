using LeetU.Data.Interfaces;
using LeetU.Models;
using LeetU.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace LeetU.Services;

/// <summary>
/// The student queries. Contains the BUSINESS LOGIC for reading courses. This includes marshalling the data access for controllers to the data layer.
/// We use projections to fetch only the data we need from the database. Then we convert the projection to a model.
/// We do not send entities over the wire, we always transform them to models
/// </summary>
public class StudentQueries : IStudentQueries
{
    private readonly IReadableRepository _repository;

    public StudentQueries(IReadableRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Student>> GetStudents(params long[] studentIds)
    {
        var studentsSpec =
            from student in _repository.Set<Data.Entities.Student>()
            where studentIds.Any(id => student.Id == id) || studentIds.Length == 0
            select new
            {
                student.Id,
                student.Name,
                student.Surname,
                student.DateOfBirth,
                student.Sex,
                Address = new
                {
                    student.Address.Id,
                    student.Address.AddressLine1,
                    student.Address.AddressLine2,
                    student.Address.AddressLine3,
                    student.Address.Town,
                    student.Address.County,
                    student.Address.PostCode
                }
            };
        var students = await studentsSpec.ToListAsync();

        return students.Select(entity => new Student()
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
        }).ToList();
    }

    public async Task<IEnumerable<StudentWithCourses>> GetStudentsWithCourses(params long[] studentIds)
    {
        var studentsSpec =
            from student in _repository.Set<Data.Entities.Student>()
            where studentIds.Contains(student.Id) || studentIds.Length == 0
            select new
            {
                student.Id,
                student.Name,
                student.Surname,
                student.DateOfBirth,
                student.Sex,
                Address = new
                {
                    student.Address.Id,
                    student.Address.AddressLine1,
                    student.Address.AddressLine2,
                    student.Address.AddressLine3,
                    student.Address.Town,
                    student.Address.County,
                    student.Address.PostCode
                },
                Courses = student.StudentCourses.Select(sc => new
                {
                    sc.Course.Id,
                    sc.Course.Name,
                    sc.Course.Description,
                    sc.Course.StartDate
                })
            };
        var students = await studentsSpec.ToListAsync();

        return students.Select(entity => new StudentWithCourses()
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
        }).ToList();
    }
}
