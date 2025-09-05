using System.Xml.Linq;
using Trees.Infrastructure.Exceptions;

namespace Trees.Domain.Entities
{
    public class Node
    {
        public long Id { get; private set; }
        public string Name { get; private set; } = string.Empty;

        public long TreeId { get; private set; }
        public Tree Tree { get; private set; } = null!;

        public long? ParentId { get; private set; }
        public Node? Parent { get; private set; }

        public ICollection<Node> Children { get; private set; } = [];

        public static Node CreateRoot(Tree tree, string name)
        {
            return new Node
            {
                Name = name,
                Tree = tree,
                ParentId = null
            };
        }

        public static Node CreateChild(Tree tree, long parentId, string name)
        {
            var node = new Node
            {
                TreeId = tree.Id,
                Name = name,
                ParentId = parentId
            };

            return node;
        }

        public void Rename(string newName)
        {
            if (string.IsNullOrWhiteSpace(newName))
                throw new SecureException("Node name cannot be empty");

            if (newName.Length > 255)
                throw new SecureException("Node name cannot exceed 255 characters");

            Name = newName;
        }

        public void RemoveChild(long childId)
        {
            var childToRemove = Children.FirstOrDefault(c => c.Id == childId);
            if (childToRemove != null)
            {
                Children.Remove(childToRemove);
            }
        }

        public bool HasDirectChildWithName(string name)
        {
            return Children.Any(child => child.Name == name);
        }
    }
}
