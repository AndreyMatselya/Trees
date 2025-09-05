namespace Trees.API.Models.Tree
{
    public record DeleteTreeNodeRequest(
        string TreeName,
        long NodeId);
}
