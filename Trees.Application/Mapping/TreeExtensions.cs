using Trees.Application.Models;
using Trees.Domain.Entities;

namespace Trees.Application.Mapping
{
    public static class TreeExtensions
    {
        public static List<FlattenedNode> ToFlattenedNodes(this Tree tree)
        {
            if (tree?.Nodes == null)
                return new List<FlattenedNode>();

            return tree.Nodes.Select(n => new FlattenedNode
            {
                Id = n.Id,
                Name = n.Name,
                ParentNodeId = n.ParentId
            }).ToList();
        }
    }
}
