using MediatR;
using Trees.Domain.Interfaces;

namespace Trees.Application.Commands.Tree
{
    public class CreateTreeCommandHandler : IRequestHandler<CreateTreeCommand, long>
    {
        private readonly ITreeRepository<Domain.Entities.Tree, string> _treeRepository;

        public CreateTreeCommandHandler(ITreeRepository<Domain.Entities.Tree, string> treeRepository)
        {
            _treeRepository = treeRepository;
        }

        public async Task<long> Handle(CreateTreeCommand request, CancellationToken cancellationToken)
        {
            var tree = Domain.Entities.Tree.Create(request.TreeName, request.RootNodeName); 

            await _treeRepository.AddAsync(tree, cancellationToken);

            return tree.Id;
        }
    }
}
