namespace RAG.Project.API.Helpers.Interfaces
{
    public interface IPdfTextExtractor
    {
        Task<string> ExtractAsync(Stream pdfStream, CancellationToken cancellationToken = default);
    }
}
