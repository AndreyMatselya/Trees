using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Trees.API.Models;
using Trees.API.Models.Journal;
using Trees.Application.Queries.Journal;

namespace Trees.API.Controllers
{
    [ApiController]
    public class JournalController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;

        public JournalController(IMediator mediator, IMapper mapper)
        {
            _mediator = mediator;
            _mapper = mapper;
        }

        [HttpPost("api.user.journal.getRange")]
        public async Task<ActionResult<MRange_MJournalInfo>> GetRange(
            [FromQuery] PaginationRequest paginationRequest,
            [FromBody] VJournalFilter? filter = null)
        {
            var query = new GeRangeJournalsQuery(paginationRequest.Skip, paginationRequest.Take, filter?.From, filter?.To, filter?.Search);
            var items = await _mediator.Send(query);

            return new MRange_MJournalInfo(paginationRequest.Skip, items.Count, [.. items.Select(_mapper.Map<MJournalInfo>)]);
        }

        [HttpPost("api.user.journal.getSingle")]
        public async Task<ActionResult<MJournal>> GetSingle([FromQuery] GetSingleJournalRequest request)
        {
            var item = await _mediator.Send(new GetSingleJournalQuery(request.Id));
            return item == null ? NotFound() : Ok(_mapper.Map<MJournal>(item));
        }
    }
}
