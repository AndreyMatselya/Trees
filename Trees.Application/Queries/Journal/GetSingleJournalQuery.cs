using MediatR;
using Trees.Application.Models;

namespace Trees.Application.Queries.Journal
{
    public record GetSingleJournalQuery(long Id) : IRequest<JournalItem?>;
}
