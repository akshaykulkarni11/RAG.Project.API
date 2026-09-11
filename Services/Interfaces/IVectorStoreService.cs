using RAG.Project.API.Models.DTOs;

namespace RAG.Project.API.Services.Interfaces
{
    public interface IVectorStoreService
    {
        Task AddAsync(IEnumerable<DocumentChunk> chunks,CancellationToken cancellationToken = default);

        Task<IReadOnlyList<DocumentChunk>> SearchAsync(string query,int topK = 5,CancellationToken cancellationToken = default);
    }
}
