namespace RAG.Project.API.Services.Interfaces
{
    public interface IOllamaChatService
    {
        Task<string> ChatAsync(
            string prompt,
            CancellationToken cancellationToken = default);
    }
}
