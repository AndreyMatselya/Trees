namespace Trees.Domain.Interfaces
{
    public interface ICrudRepository<TEntity, TKeySelector>
    {
        Task<TEntity?> FindAsync(TKeySelector val, CancellationToken token);
        Task AddAsync(TEntity entity, CancellationToken token);
        Task UpdateAsync(TEntity entity, CancellationToken token);
    }
}
