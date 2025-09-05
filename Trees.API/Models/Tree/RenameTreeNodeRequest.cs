namespace Trees.API.Models.Tree
{
    public record RenameTreeNodeRequest(
        string TreeName,
        long NodeId,
        string NewNodeName);
}
