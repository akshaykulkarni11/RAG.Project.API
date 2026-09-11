namespace RAG.Project.API.Services.Interfaces
{
    public interface IIngestionService
    {
        Task IngestPdfAsync(Stream stream, string fileName, CancellationToken cancellationToken = default);

        Task IngestTextAsync(string text, string fileName, CancellationToken cancellationToken = default);
    }
}
