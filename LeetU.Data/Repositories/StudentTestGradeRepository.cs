using LeetU.Data.Context;
using LeetU.Data.Entities;
using LeetU.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LeetU.Data.Repositories;

/// <summary>
/// Repository for StudentTestGrade entity operations. Inherits basic CRUD operations from RepositoryCrud.
/// If there are any repository operations that are specialized for student test grades, they would go here.
/// </summary>
public class StudentTestGradeRepository : RepositoryCrud<StudentTestGrade>, IStudentTestGradeRepositoryCrud
{
    public StudentTestGradeRepository(StudentContext context) : base(context)
    {
    }

    public DbSet<T> Set<T>() where T : class => Context.Set<T>();
}
