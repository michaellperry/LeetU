namespace LeetU.Data.Interfaces;

public interface IWritableRepository : IReadableRepository
{
    Task<int> SaveChangesAsync();
}