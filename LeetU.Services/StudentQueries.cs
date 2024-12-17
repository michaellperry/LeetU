using LeetU.Data.Interfaces;
using LeetU.Models;
using LeetU.Services.Interfaces;
using LeetU.Services.Projections;
using LeetU.Services.Mappers;
using Microsoft.EntityFrameworkCore;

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
        var studentsSpec = _repository.Set<Data.Entities.Student>()
            .Where(student => studentIds.Any(id => student.Id == id) || studentIds.Length == 0)
            .AsStudentProjections();
        List<StudentProjection> studentProjections = await studentsSpec.ToListAsync();

        return studentProjections.Select(StudentMapper.ToStudent).ToList();
    }

    public async Task<IEnumerable<StudentWithCourses>> GetStudentsWithCourses(params long[] studentIds)
    {
        var studentsSpec = _repository.Set<Data.Entities.Student>()
            .Where(student => studentIds.Contains(student.Id) || studentIds.Length == 0)
            .AsStudentWithCoursesProjections();
        List<StudentWithCoursesProjection> studentProjections = await studentsSpec.ToListAsync();

        return studentProjections.Select(StudentMapper.ToStudentWithCourses).ToList();
    }
}
