using AutoMapper;
using MediatR;
using Trees.Domain.Entities;
using Trees.Domain.Interfaces;

namespace Trees.Application.Queries.Journal
{
    public class GetSingleJournalQueryHandler : IRequestHandler<GetSingleJournalQuery, Models.JournalItem?>
    {
        private readonly IJournalRepository<JournalItem, long> _journalRepository;
        private readonly IMapper _mapper;

        public GetSingleJournalQueryHandler(IJournalRepository<JournalItem, long> journalRepository, IMapper mapper)
        {
            _journalRepository = journalRepository;
            _mapper = mapper;
        }

        public async Task<Models.JournalItem?> Handle(GetSingleJournalQuery request, CancellationToken cancellationToken)
        {
            var journal = await _journalRepository.FindAsync(request.Id, cancellationToken);
            return journal == null ? null : _mapper.Map<Models.JournalItem>(journal);
        }
    }
}
