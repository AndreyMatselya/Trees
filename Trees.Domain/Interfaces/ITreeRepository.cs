using Trees.Domain.Entities;

namespace Trees.Domain.Interfaces
{
    public interface ITreeRepository<TEntity, TSelector> : ICrudRepository<TEntity, TSelector> where TEntity : Tree
    {
    }
}
