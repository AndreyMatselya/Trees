using AutoMapper;
using MediatR;
using Trees.Application.Models;
using Trees.Domain.Interfaces;

namespace Trees.Application.Queries.Journal
{
    public class GeRangeJournalsQueryHandler : IRequestHandler<GeRangeJournalsQuery, IReadOnlyCollection<JournalItemShort>>
    {
        private readonly IJournalRepository<Domain.Entities.JournalItem, long> _journalRepository;
        private readonly IMapper _mapper;

        public GeRangeJournalsQueryHandler(IJournalRepository<Domain.Entities.JournalItem, long> journalRepository, IMapper mapper)
        {
            _journalRepository = journalRepository;
            _mapper = mapper;
        }

        public async Task<IReadOnlyCollection<JournalItemShort>> Handle(GeRangeJournalsQuery request, CancellationToken cancellationToken)
        {
            var filter = new Domain.Dto.JournalFilter(request.From, request.To, request.Search);
            var journalItems = await _journalRepository.Search(request.Skip, request.Take, filter, cancellationToken);

            return [.. journalItems.Select(_mapper.Map<JournalItemShort>)];
        }
    }
}
