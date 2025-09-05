using MediatR;

namespace Trees.Application.Commands.Journal
{
    public record LogExceptionCommand(Exception Exception, string? QueryParameters, string? BodyParameters) : IRequest<long>;
}
