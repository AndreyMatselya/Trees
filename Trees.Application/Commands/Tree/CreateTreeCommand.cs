using MediatR;

namespace Trees.Application.Commands.Tree
{
    public record CreateTreeCommand(string TreeName, string RootNodeName = "root") : IRequest<long>;
}
