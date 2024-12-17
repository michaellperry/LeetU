using LeetU.Data.Context;
using LeetU.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LeetU.Data.Repositories;

public class Repository : IWritableRepository
{
    private readonly StudentContext _context;
    public Repository(StudentContext context)
    {
        _context = context;
    }

    public DbSet<T> Set<T>() where T : class => _context.Set<T>();

    public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();
}