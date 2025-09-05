using MediatR;
using Trees.Domain.Entities;
using Trees.Domain.Interfaces;

namespace Trees.Application.Commands.Journal
{
    public class LogExceptionCommandHandler : IRequestHandler<LogExceptionCommand, long>
    {
        private readonly IJournalRepository<JournalItem, long> _journalRepository;

        public LogExceptionCommandHandler(IJournalRepository<JournalItem, long> repository)
        {
            _journalRepository = repository;
        }

        public async Task<long> Handle(LogExceptionCommand request, CancellationToken ct)
        {
            var journalEntry = JournalItem.Create(request.QueryParameters, request.BodyParameters, 
                string.Concat(request.Exception.Message, "\n", request.Exception.StackTrace));
            
            await _journalRepository.AddAsync(journalEntry, ct);

            return journalEntry.Id;
        }
    }
}
