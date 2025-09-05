using AutoMapper;
using MediatR;
using Trees.Application.Mapping;
using Trees.Domain.Interfaces;

namespace Trees.Application.Queries.Tree
{
    public class GetTreeQueryHandler : IRequestHandler<GetTreeQuery, GetTreeQueryResult?>
    {
        private readonly ITreeRepository<Domain.Entities.Tree, string> _treeRepository;
        private readonly IMapper _mapper;

        public GetTreeQueryHandler(ITreeRepository<Domain.Entities.Tree, string> treeRepository, IMapper mapper)
        {
            _treeRepository = treeRepository;
            _mapper = mapper;
        }

        public async Task<GetTreeQueryResult?> Handle(GetTreeQuery request, CancellationToken cancellationToken)
        {
            var tree = await _treeRepository.FindAsync(request.TreeName, cancellationToken);

            if (tree == null)
                return null;

            return new GetTreeQueryResult(request.TreeName, tree.ToFlattenedNodes());
        }
    }
}
