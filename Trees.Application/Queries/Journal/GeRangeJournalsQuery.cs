using MediatR;
using Trees.Application.Models;

namespace Trees.Application.Queries.Journal
{
    public record GeRangeJournalsQuery(int Skip, int Take, DateTime? From, DateTime? To, string? Search) : IRequest<IReadOnlyCollection<JournalItemShort>>;
}
