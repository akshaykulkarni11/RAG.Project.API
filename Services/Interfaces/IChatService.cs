namespace RAG.Project.API.Services.Interfaces
{
    public interface IChatService
    {
        Task<string> AskAsync(string question, CancellationToken cancellationToken = default);
    }
}
