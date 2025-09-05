namespace Trees.Application.Models
{
    public record FlattenedNode
    {
        public required long Id { get; init; }
        public required string Name { get; init; }
        public long? ParentNodeId { get; init; }
    }
}
