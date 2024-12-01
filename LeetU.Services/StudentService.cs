using LeetU.Data.Interfaces;
using LeetU.Models;
using LeetU.Services.Exceptions;
using LeetU.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace LeetU.Services;

/// <summary>
/// The student service. Contains the BUSINESS LOGIC for anything to do with courses. This includes marshalling the data access for controllers to the data layer.
/// We use mappers to map Entities to Models and vice versa. We do not send entities over the wire, we always transform them to models
/// </summary>
public class StudentService : IStudentService
{
    private readonly IStudentRepositoryCrud _studentRepositoryCrud;
    private readonly IStudentCourseRepositoryCrud _studentCourseRepositoryCrud;
    private readonly ICourseRepository _courseRepository;

    public StudentService(IStudentRepositoryCrud studentRepositoryCrud, 
                          IStudentCourseRepositoryCrud studentCourseRepositoryCrud,
                          ICourseRepository courseRepository)
    {
        _studentRepositoryCrud = studentRepositoryCrud;
        _studentCourseRepositoryCrud = studentCourseRepositoryCrud;
        _courseRepository = courseRepository;
    }

    public async Task<bool> HasCourse(long studentId, long courseId)
    {
        return _studentCourseRepositoryCrud.HasCourse(studentId, courseId);
    }

    public async Task<int> SetStudentAsync(Student student)
    {
        // Fetch entity graph: not used for a top-level entity

        // Validate inputs
        if (student.Address == null)
        {
            return 0;
        }

        // Modify graph
        var studentEntity = new Data.Entities.Student()
        {
            //Id = student.Id,   Do not set the ID
            Name = student.Name,
            Address = new Data.Entities.Address
            {
                AddressLine1 = student.Address.AddressLine1 ?? "",
                AddressLine2 = student.Address.AddressLine2,
                AddressLine3 = student.Address.AddressLine3,
                Town = student.Address.Town,
                County = student.Address.County,
                PostCode = student.Address.PostCode
            },
            DateOfBirth = student.DateOfBirth.ToShortDateString()
        };
        _studentRepositoryCrud.Set<Data.Entities.Student>().Add(studentEntity);

        // Save changes
        var rowsAffected = await _studentRepositoryCrud.SaveChangesAsync();
        return rowsAffected;
    }

    public async Task<int> UpdateStudentAsync(Student student)
    {
        if (student.Address == null)
            return 0;

        // Fetch entity graph
        var studentSpec =
            from s in _studentRepositoryCrud.Set<Data.Entities.Student>()
            where s.Id == student.Id
            select new
            {
                student = s,
                address = s.Address
            };
        var result = await studentSpec.FirstOrDefaultAsync();

        // Validate inputs
        if (result == null)
            return 0;

        // Modify graph
        result.student.Name = student.Name;
        result.address.AddressLine1 = student.Address.AddressLine1 ?? "";
        result.address.AddressLine2 = student.Address.AddressLine2;
        result.address.AddressLine3 = student.Address.AddressLine3;
        result.address.Town = student.Address.Town;
        result.address.County = student.Address.County;
        result.address.PostCode = student.Address.PostCode;
        result.student.DateOfBirth = student.DateOfBirth.ToShortDateString();

        // Save changes
        var rowsAffected = await _studentRepositoryCrud.SaveChangesAsync();
        return 1;
    }

    public async Task<IEnumerable<StudentWithCourses>> GetStudentsWithCourses(params long[] studentIds)
    {
        // Fetch projection
        var studentsSpec =
            from student in _studentRepositoryCrud.Set<Data.Entities.Student>()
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

        // Validate inputs occurs in the controller

        // Transform projection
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

    public async Task<int> SetStudentCourseAsync(long studentId, long courseId)
    {
        // Fetch entity graph
        var studentSpec =
            from student in _studentRepositoryCrud.Set<Data.Entities.Student>()
            where student.Id == studentId
            select new
            {
                student,
                hasCourse = student.StudentCourses.Any(sc => sc.CourseId == courseId)
            };
        var result = await studentSpec.FirstOrDefaultAsync();

        // Validate inputs
        if (result == null)
            throw new EntityNotFoundException($"The student with id {studentId} was not found");
        if (result.hasCourse)
            throw new CourseAlreadyAssignedException(studentId, courseId);

        // Fetch more of the entity graph
        var coursesSpec =
            from course in _studentRepositoryCrud.Set<Data.Entities.Course>()
            where course.Id == courseId
            select course;
        var resultCourse = await coursesSpec.FirstOrDefaultAsync();

        // Validate course inputs
        if (resultCourse == null)
            throw new EntityNotFoundException($"The course with id {courseId} was not found");

        // Modify graph
        var studentCourseEntity = new Data.Entities.StudentCourse()
        {
            Student = result.student,
            Course = resultCourse
        };
        _studentRepositoryCrud.Set<Data.Entities.StudentCourse>().Add(studentCourseEntity);

        // Save changes
        var rowsAffected = await _studentRepositoryCrud.SaveChangesAsync();
        return rowsAffected;
    }

    public async Task<IEnumerable<Student>> GetStudents(params long[] studentIds)
    {
        // Fetch projection
        var studentsSpec =
            from student in _studentRepositoryCrud.Set<Data.Entities.Student>()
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

        // Validate inputs occurs in the controller

        // Transform projection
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
}