using System.Text;
using Trees.API.Common.Interfaces;

namespace Trees.API.Middlewares
{
    public class RequestBodyCaptureMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IRequestBodyStorage _storage;

        public RequestBodyCaptureMiddleware(RequestDelegate next, IRequestBodyStorage storage)
        {
            _next = next;
            _storage = storage;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            context.Request.EnableBuffering();

            using var reader = new StreamReader(
                context.Request.Body,
                Encoding.UTF8,
                leaveOpen: true);

            var body = await reader.ReadToEndAsync();
            context.Request.Body.Position = 0;

            if (!string.IsNullOrWhiteSpace(body))
            {
                _storage.SetRequestBody(body);
            }

            await _next(context);
        }
    }
}
