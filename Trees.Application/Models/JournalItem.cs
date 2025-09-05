namespace Trees.Application.Models
{
    public record JournalItem(long Id, string? QueryParameters, string? BodyParameters, string? StackTrace, DateTime CreatedAt);
}
