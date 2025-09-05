using MediatR;

namespace Trees.Application.Commands.Tree
{
    public record CreateNodeCommand(string Name, long ParentNodeId, string TreeName) : IRequest<long>;
}
