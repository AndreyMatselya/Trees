using Trees.Application.Models;

namespace Trees.Application.Queries.Tree
{
    public record GetTreeQueryResult(string TreeName, ICollection<FlattenedNode> FlattenedNodes);
}
