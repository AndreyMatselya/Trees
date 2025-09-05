using Microsoft.EntityFrameworkCore;
using Trees.Domain.Entities;
using Trees.Domain.Interfaces;

namespace Trees.Infrastructure.Implementations
{
    public class TreeRepository : ITreeRepository<Tree, string>
    {
        private readonly TreeDbContext _context;

        public TreeRepository(TreeDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task AddAsync(Tree tree, CancellationToken token)
        {
            await _context.AddAsync(tree, token);
            await _context.SaveChangesAsync(token);
        }

        public async Task<Tree?> FindAsync(string val, CancellationToken token)
        {
            return await _context.Trees
                .Include(t => t.Nodes)
                .ThenInclude(r => r.Children) 
                .ThenInclude(c => c.Children)
                .FirstOrDefaultAsync(t => t.Name == val, token);
        }

        public async Task UpdateAsync(Tree tree, CancellationToken token)
        {
            _context.Update(tree);
            await _context.SaveChangesAsync(token);
        }
    }
}
