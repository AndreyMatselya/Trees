using MediatR;
using System.Web;
using Trees.API.Common.Interfaces;
using Trees.Application.Commands.Journal;
using Trees.Infrastructure.Exceptions;

namespace Trees.API.Middlewares
{
    public class ExceptionHandlingMiddleware(RequestDelegate next)
    {
        public async Task InvokeAsync(HttpContext context, IMediator mediator, IRequestBodyStorage requestBodyStorage, ILogger<ExceptionHandlingMiddleware> logger)
        {
            try
            {
                await next(context);
            }
            catch (Exception ex)
            {
                try
                {
                    context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                    context.Response.ContentType = "application/json";

                    var id = await HandleExceptionAsync(context, ex, mediator, requestBodyStorage);

                    var responseTask = ex switch
                    {
                        SecureException secureEx => WriteSecureExceptionResponse(context, id, ex.Message),
                        _ => WriteGenericExceptionResponse(context, id)
                    };

                    await responseTask;
                }
                catch (Exception)
                {
                    logger.LogError(ex, "Error occured when saving journal");
                    await WriteGenericExceptionResponse(context, -1);
                }
            }
        }

        private async Task WriteSecureExceptionResponse(HttpContext context, long journalId, string message)
        {
            await context.Response.WriteAsJsonAsync(new
            {
                type = "Secure",
                id = journalId,
                data = new { message }
            });
        }

        private async Task WriteGenericExceptionResponse(HttpContext context, long journalId)
        {
            await context.Response.WriteAsJsonAsync(new
            {
                type = "Exception",
                id = journalId,
                data = new { message = $"Internal server error ID = {journalId}" }
            });
        }

        private async Task<long> HandleExceptionAsync(
            HttpContext context,
            Exception journalEx,
            IMediator mediator, 
            IRequestBodyStorage requestBodyStorage)
        {
            var queryParms = ExtractQueryParameters(context);
            var bodyParms = requestBodyStorage.GetRequestBody();
            return await mediator.Send(new LogExceptionCommand(journalEx, queryParms, bodyParms));
        }

        private static string? ExtractQueryParameters(HttpContext context)
        {
            return HttpUtility.UrlDecode(context.Request.QueryString.Value);
        }
    }
}
