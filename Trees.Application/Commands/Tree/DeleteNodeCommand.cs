using MediatR;

namespace Trees.Application.Commands.Tree
{
    public record DeleteNodeCommand(string TreeName, long NodeId) : IRequest<Unit>;
}
