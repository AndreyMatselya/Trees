namespace Trees.API.Models.Journal
{
    public record MJournal(long Id, long EventId, string Text, DateTime CreatedAt);
}
