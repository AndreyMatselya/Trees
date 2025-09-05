namespace Trees.API.Models.Tree
{
    public record MNode(long Id, string Name, ICollection<MNode> Children);
}
