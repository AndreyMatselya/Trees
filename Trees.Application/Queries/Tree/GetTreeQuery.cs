using MediatR;
namespace Trees.Application.Queries.Tree
{
    public record GetTreeQuery(string TreeName) : IRequest<GetTreeQueryResult?>;
}
