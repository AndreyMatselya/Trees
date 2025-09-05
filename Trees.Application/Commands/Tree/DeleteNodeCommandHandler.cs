using MediatR;
using Trees.Domain.Interfaces;
using Trees.Infrastructure.Exceptions;

namespace Trees.Application.Commands.Tree
{
    public class DeleteNodeCommandHandler : IRequestHandler<DeleteNodeCommand, Unit>
    {
        private readonly ITreeRepository<Domain.Entities.Tree, string> _treeRepository;

        public DeleteNodeCommandHandler(ITreeRepository<Domain.Entities.Tree, string> treeRepository)
        {
            _treeRepository = treeRepository;
        }

        public async Task<Unit> Handle(DeleteNodeCommand request, CancellationToken cancellationToken)
        {
            var tree = await _treeRepository.FindAsync(request.TreeName, cancellationToken);
            if (tree == null)
                throw new SecureException($"Tree with name {request.TreeName} not found");

            tree.RemoveNode(request.NodeId);
            await _treeRepository.UpdateAsync(tree, cancellationToken);

            return Unit.Value;
        }
    }
}
