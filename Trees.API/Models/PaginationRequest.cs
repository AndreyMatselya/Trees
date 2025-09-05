namespace Trees.API.Models
{
    public record PaginationRequest(int Skip = 0, int Take = 100);
}
