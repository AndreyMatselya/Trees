namespace Trees.API.Common.Interfaces
{
    public interface IRequestBodyStorage
    {
        string GetRequestBody();
        void SetRequestBody(string body);
    }
}
