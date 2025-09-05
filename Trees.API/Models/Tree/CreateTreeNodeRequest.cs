namespace Trees.API.Models.Tree
{
    public record CreateTreeNodeRequest(
     string TreeName,
     long ParentNodeId,
     string NodeName);
}
