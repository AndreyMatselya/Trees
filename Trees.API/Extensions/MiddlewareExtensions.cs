using Trees.API.Middlewares;

namespace Trees.API.Extensions
{
    public static class MiddlewareExtensions
    {
        public static IApplicationBuilder UseExceptionHandling(this IApplicationBuilder app)
        {
            return app.UseMiddleware<ExceptionHandlingMiddleware>();
        }

        public static IApplicationBuilder UseRequestBodyCapture(this IApplicationBuilder app)
        {
            return app.UseMiddleware<RequestBodyCaptureMiddleware>();
        }
    }
}
