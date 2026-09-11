using RAG.Project.API.Helpers;
using RAG.Project.API.Helpers.Interfaces;
using RAG.Project.API.Models.DTOs;
using RAG.Project.API.Services.Interfaces;

namespace RAG.Project.API.Services
{
    public class IngestionService : IIngestionService
    {
        private readonly IPdfTextExtractor _pdfExtractor;
        private readonly ITextChunker _chunker;
        private readonly IVectorStoreService _vectorStore;

        public IngestionService(IPdfTextExtractor pdfExtractor, ITextChunker chunker, IVectorStoreService vectorStore)
        {
            _pdfExtractor = pdfExtractor;
            _chunker = chunker;
            _vectorStore = vectorStore;
        }

        public async Task IngestPdfAsync(Stream stream, string fileName, CancellationToken cancellationToken = default)
        {
            var text = await _pdfExtractor.ExtractAsync(stream, cancellationToken);

            await IngestTextAsync(
                text,
                fileName,
                cancellationToken);
        }

        public async Task IngestTextAsync(string text, string fileName, CancellationToken cancellationToken = default)
        {
            var documentId = Guid.NewGuid().ToString();

            var chunks = _chunker
                .Chunk(text)
                .Select((content, index) =>
                    new DocumentChunk
                    {
                        Id = Guid.NewGuid().ToString(),
                        DocumentId = documentId,
                        FileName = fileName,
                        ChunkIndex = index,
                        Content = content
                    })
                .ToList();

            await _vectorStore.AddAsync(
                chunks,
                cancellationToken);
        }
    }
}
