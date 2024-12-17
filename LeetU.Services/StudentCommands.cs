using LeetU.Data.Interfaces;
using LeetU.Services.Exceptions;
using LeetU.Services.Interfaces;
using LeetU.Services.Projections;
using Microsoft.EntityFrameworkCore;

namespace LeetU.Services;

/// <summary>
/// The student commands. Contains the BUSINESS LOGIC for modifying courses.
/// We fetch the entity graph, verify inputs, modify the graph, and save changes.
/// </summary>
public class StudentCommands : IStudentCommands
{
    private readonly IWritableRepository _repository;

    public StudentCommands(IWritableRepository repository)
    {
        _repository = repository;
    }

    public async Task<int> UpdateStudentAsync(StudentProjection student)
    {
        if (student.Address == null)
            return 0;

        var studentSpec =
            from s in _repository.Set<Data.Entities.Student>()
            where s.Id == student.Id
            select new
            {
                student = s,
                address = s.Address
            };
        var result = await studentSpec.FirstOrDefaultAsync();

        if (result == null)
            return 0;

        result.student.Name = student.Name;
        result.address.AddressLine1 = student.Address.AddressLine1 ?? "";
        result.address.AddressLine2 = student.Address.AddressLine2;
        result.address.AddressLine3 = student.Address.AddressLine3;
        result.address.Town = student.Address.Town;
        result.address.County = student.Address.County;
        result.address.PostCode = student.Address.PostCode;
        result.student.DateOfBirth = student.DateOfBirth;

        var rowsAffected = await _repository.SaveChangesAsync();
        return 1;
    }

    public async Task<int> SetStudentCourseAsync(long studentId, long courseId)
    {
        var studentSpec =
            from student in _repository.Set<Data.Entities.Student>()
            where student.Id == studentId
            select new
            {
                student,
                hasCourse = student.StudentCourses.Any(sc => sc.CourseId == courseId)
            };
        var result = await studentSpec.FirstOrDefaultAsync();

        if (result == null)
            throw new EntityNotFoundException($"The student with id {studentId} was not found");
        if (result.hasCourse)
            throw new CourseAlreadyAssignedException(studentId, courseId);

        var coursesSpec =
            from course in _repository.Set<Data.Entities.Course>()
            where course.Id == courseId
            select course;
        var resultCourse = await coursesSpec.FirstOrDefaultAsync();

        if (resultCourse == null)
            throw new EntityNotFoundException($"The course with id {courseId} was not found");

        var studentCourseEntity = new Data.Entities.StudentCourse()
        {
            Student = result.student,
            Course = resultCourse
        };
        _repository.Set<Data.Entities.StudentCourse>().Add(studentCourseEntity);

        var rowsAffected = await _repository.SaveChangesAsync();
        return rowsAffected;
    }
}
