namespace Trees.API.Models.Journal
{
    public record MRange_MJournalInfo(int Skip, int Count, ICollection<MJournalInfo>? Items);
}
