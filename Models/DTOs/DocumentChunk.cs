namespace RAG.Project.API.Models.DTOs
{
    public class DocumentChunk
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();

        public string DocumentId { get; set; } = default!;

        public string FileName { get; set; } = default!;

        public int ChunkIndex { get; set; }

        public string Content { get; set; } = default!;
    }
}
