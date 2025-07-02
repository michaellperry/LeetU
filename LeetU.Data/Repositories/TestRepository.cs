using LeetU.Data.Context;
using LeetU.Data.Entities;
using LeetU.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LeetU.Data.Repositories;

/// <summary>
/// Repository for Test entity operations. Inherits basic CRUD operations from RepositoryCrud.
/// If there are any repository operations that are specialized for tests, they would go here.
/// </summary>
public class TestRepository : RepositoryCrud<Test>, ITestRepositoryCrud
{
    public TestRepository(StudentContext context) : base(context)
    {
    }

    public DbSet<T> Set<T>() where T : class => Context.Set<T>();
}
