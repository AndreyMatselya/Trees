namespace Trees.Domain.Entities
{
    public class JournalItem
    {
        public long Id { get; private set; }
        public string? QueryParameters { get; private set; }
        public string? BodyParameters { get; private set; }
        public string? StackTrace { get; private set; }
        public DateTime CreatedAt { get; private set; }

        public static JournalItem Create(string? queryParm, string? bodyParm, string? stackTrace)
        {
            return new JournalItem
            {
                QueryParameters = queryParm,
                BodyParameters = bodyParm,
                StackTrace = stackTrace,
                CreatedAt = DateTime.UtcNow
            };
        }
    }
}
