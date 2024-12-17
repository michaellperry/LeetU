using Microsoft.EntityFrameworkCore;

namespace LeetU.Data.Interfaces;

public interface IReadableRepository
{
    DbSet<T> Set<T>() where T : class;
}