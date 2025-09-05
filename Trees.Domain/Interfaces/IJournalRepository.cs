using Trees.Domain.Dto;
using Trees.Domain.Entities;

namespace Trees.Domain.Interfaces
{
    public interface IJournalRepository<TEntity, TSelector> : ICrudRepository<TEntity, TSelector> where TEntity : JournalItem
    {
        Task<IEnumerable<JournalItemShort>> Search(int skip, int take, JournalFilter filter, CancellationToken token);
    }
}
