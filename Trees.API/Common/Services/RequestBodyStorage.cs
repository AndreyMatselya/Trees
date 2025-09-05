using Trees.API.Common.Interfaces;

namespace Trees.API.Common.Services
{
    public class RequestBodyStorage : IRequestBodyStorage
    {
        private readonly AsyncLocal<string> _requestBody = new AsyncLocal<string>();

        public string GetRequestBody() => _requestBody.Value;
        public void SetRequestBody(string body) => _requestBody.Value = body;
    }
}
