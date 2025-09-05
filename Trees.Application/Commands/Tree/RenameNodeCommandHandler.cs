using MediatR;
using Trees.Domain.Interfaces;
using Trees.Infrastructure.Exceptions;

namespace Trees.Application.Commands.Tree
{
    public class RenameNodeCommandHandler : IRequestHandler<RenameNodeCommand, Unit>
    {
        private readonly ITreeRepository<Domain.Entities.Tree, string> _treeRepository;

        public RenameNodeCommandHandler(ITreeRepository<Domain.Entities.Tree, string> treeRepository)
        {
            _treeRepository = treeRepository;
        }

        public async Task<Unit> Handle(RenameNodeCommand request, CancellationToken cancellationToken)
        {
            var tree = await _treeRepository.FindAsync(request.TreeName, cancellationToken);
            if (tree == null)
                throw new SecureException($"Tree with name {request.TreeName} not found");

            tree.RenameNode(request.TreeName, request.NodeId, request.NewNodeName);

            await _treeRepository.UpdateAsync(tree, cancellationToken);

            return Unit.Value;
        }
    }
}
