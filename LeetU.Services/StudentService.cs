using LeetU.Data.Interfaces;
using LeetU.Models;
using LeetU.Services.Exceptions;
using LeetU.Services.Interfaces;
using LeetU.Services.Mappers;
using Microsoft.EntityFrameworkCore;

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
        var entities = _studentCourseRepositoryCrud.Get(s => studentIds.Any(id => s.StudentId == id) || studentIds.Length == 0, null, "Student", "Course", "Student.Address");

        var groupedCourses = entities.GroupBy(g => g.Student);

        return groupedCourses.Select(group =>
        {
            var student = group.Key;
            var studentWithCourses = EntityToModel.CreateStudentFromEntity<StudentWithCourses>(student);
            var courses = group.Select(x => x.Course);

            studentWithCourses.Courses = EntityToModel.CreateCoursesFromEntities(courses);

            return studentWithCourses;
        }).ToList();
    }

    public async Task<int> SetStudentCourseAsync(long studentId, long courseId)
    {
        if (_studentCourseRepositoryCrud.HasCourse(studentId, courseId))
            throw new CourseAlreadyAssignedException(studentId, courseId);
        
        var courseEntity = await _courseRepository.GetAsync(courseId);

        if (courseEntity == null)
            throw new EntityNotFoundException($"The course with id {courseId} was not found");

        var studentEntity = _studentCourseRepositoryCrud.Get(s => s.StudentId == studentId).FirstOrDefault();

        if (studentEntity == null)
            throw new EntityNotFoundException($"The student with id {studentId} was not found");

        studentEntity.Course = courseEntity;

        _studentCourseRepositoryCrud.Update(studentEntity);

        var rowsAffected = await _courseRepository.SaveChangesAsync();
        return rowsAffected;
    }

    public async Task<IEnumerable<Student>> GetStudents(params long[] studentIds)
    {
        var entities = _studentRepositoryCrud.Get(s => studentIds.Any(id => s.Id == id) || studentIds.Length == 0, null, "Address");

        return entities
            .Select(EntityToModel.CreateStudentFromEntity<Student>)
            .ToList();
    }
}