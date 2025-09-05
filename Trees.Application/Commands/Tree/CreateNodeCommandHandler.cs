using MediatR;
using Trees.Domain.Entities;
using Trees.Domain.Interfaces;
using Trees.Infrastructure.Exceptions;

namespace Trees.Application.Commands.Tree
{
    public class CreateNodeCommandHandler : IRequestHandler<CreateNodeCommand, long>
    {
        private readonly ITreeRepository<Domain.Entities.Tree, string> _treeRepository;

        public CreateNodeCommandHandler(
            ITreeRepository<Domain.Entities.Tree, string> treeRepository)
        {
            _treeRepository = treeRepository;
        }

        public async Task<long> Handle(CreateNodeCommand request, CancellationToken cancellationToken)
        {
            var tree = await _treeRepository.FindAsync(request.TreeName, cancellationToken);
            if (tree == null)
                throw new SecureException($"Tree with name {request.TreeName} not found");

            var node = tree.AddNode(request.ParentNodeId, request.Name);
            await _treeRepository.UpdateAsync(tree, cancellationToken);
            return node.Id;
        }
    }
}
