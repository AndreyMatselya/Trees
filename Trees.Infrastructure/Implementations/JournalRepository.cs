using Microsoft.EntityFrameworkCore;
using Trees.Domain.Dto;
using Trees.Domain.Entities;
using Trees.Domain.Interfaces;

namespace Trees.Infrastructure.Implementations
{
    public class JournalRepository : IJournalRepository<JournalItem, long>
    {
        private readonly TreeDbContext _context;

        public JournalRepository(TreeDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task AddAsync(JournalItem journalItem, CancellationToken token)
        {
            await _context.AddAsync(journalItem, token);
            await _context.SaveChangesAsync(token);
        }

        public async Task<JournalItem?> FindAsync(long id, CancellationToken token)
        {
            return await _context.Journals.AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == id, token);
        }

        public async Task<IEnumerable<JournalItemShort>> Search(int skip, int take, JournalFilter filter, CancellationToken token)
        {
            var query = _context.Journals.AsQueryable();

            query = ApplyFilters(query, filter);

            var items = await query
                .OrderBy(j => j.Id)
                .Skip(skip)
                .Take(take)
                .Select(x => new JournalItemShort(x.Id, x.CreatedAt))
                .AsNoTracking()
                .ToListAsync(token);

            return items;
        }

        private IQueryable<JournalItem> ApplyFilters(IQueryable<JournalItem> query, JournalFilter filter)
        {
            if (filter.From.HasValue)
            {
                query = query.Where(j => j.CreatedAt >= filter.From.Value);
            }

            if (filter.To.HasValue)
            {
                var toDate = filter.To.Value.AddDays(1);
                query = query.Where(j => j.CreatedAt < toDate);
            }

            if (!string.IsNullOrEmpty(filter.Search))
            {
                var searchTerm = filter.Search.Trim();
                query = query.Where(j => j.StackTrace != null && j.StackTrace.Contains(searchTerm));
            }

            return query;
        }

        public Task UpdateAsync(JournalItem entity, CancellationToken token)
        {
            throw new NotImplementedException();
        }
    }
}
