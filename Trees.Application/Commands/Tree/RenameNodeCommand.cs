using MediatR;

namespace Trees.Application.Commands.Tree
{
    public record RenameNodeCommand(string TreeName, long NodeId, string NewNodeName) : IRequest<Unit>;
}
