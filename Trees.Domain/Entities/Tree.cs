using Trees.Infrastructure.Exceptions;

namespace Trees.Domain.Entities
{
    public class Tree
    {
        private Tree() { }
        private readonly List<Node> _nodes = new();
        private Node _root = new();

        public long Id { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public Node RootNode => _root;
        public virtual IReadOnlyCollection<Node> Nodes => _nodes.AsReadOnly();

        public static Tree Create(string treeName, string rootNodeName)
        {
            var tree = new Tree
            {
                Name = treeName
            };

            tree.SetRoot(Node.CreateRoot(tree, rootNodeName));
            tree._nodes.Add(tree.RootNode);
            return tree;
        }

        public void SetRoot(Node rootNode)
        {
            _root = rootNode;
        }

        public void RenameNode(string treeName, long nodeId, string newName)
        {
            var node = _nodes.FirstOrDefault(n => n.Id == nodeId);

            if (node == null)
                throw new SecureException($"Node doesn't belong to {treeName} tree");

            if (node.Parent != null && node.Parent.HasDirectChildWithName(newName))
                throw new SecureException($"Node name '{newName}' must be unique among siblings");

            node.Rename(newName);
        }

        public Node AddNode(long parentNodeId, string nodeName)
        {
            var parent = _nodes.FirstOrDefault(n => n.Id == parentNodeId);
            if (parent == null)
                throw new SecureException("Parent node is not found in this tree");

            if (parent.HasDirectChildWithName(nodeName))
                throw new SecureException($"Node name '{nodeName}' must be unique among siblings");

            var node = Node.CreateChild(this, parentNodeId, nodeName);
            _nodes.Add(node);

            return node;
        }

        public void RemoveNode(long nodeId)
        {
            var nodeToRemove = _nodes.FirstOrDefault(n => n.Id == nodeId);
            if (nodeToRemove == null)
                throw new SecureException("Node is not found");

            if (nodeToRemove.Children.Any())
                throw new SecureException("You have to delete all children nodes first");

            if (nodeToRemove.ParentId.HasValue)
            {
                var parent = _nodes.FirstOrDefault(n => n.Id == nodeToRemove.ParentId.Value) 
                    ?? throw new SecureException("Parent node is not found");
                parent.RemoveChild(nodeToRemove.Id);
            }

            _nodes.Remove(nodeToRemove);
        }
    }
}
