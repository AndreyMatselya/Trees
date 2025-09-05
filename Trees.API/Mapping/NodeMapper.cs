using Trees.API.Models.Tree;
using Trees.Application.Models;

namespace Trees.API.Mapping
{
    public static class NodeMapper
    {
        public static MNode? ToHierarchical(this IEnumerable<FlattenedNode> flattenedNodes)
        {
            if (flattenedNodes == null || !flattenedNodes.Any())
                return null;

            var nodeDict = flattenedNodes.ToDictionary(
                n => n.Id,
                n => new MNode(n.Id, n.Name, new List<MNode>()));

            MNode? rootNodes = null;

            foreach (var flattenedNode in flattenedNodes)
            {
                var node = nodeDict[flattenedNode.Id];

                if (flattenedNode.ParentNodeId.HasValue &&
                    nodeDict.TryGetValue(flattenedNode.ParentNodeId.Value, out var parent))
                {
                    parent.Children.Add(node);
                }
                else
                {
                    rootNodes = node;
                }
            }

            return rootNodes;
        }
    }
}
