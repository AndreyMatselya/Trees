namespace Trees.Domain.Dto
{
    public record JournalFilter(DateTime? From, DateTime? To, string? Search);
}
