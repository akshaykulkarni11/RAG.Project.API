using System.Text.Json.Serialization;

namespace RAG.Project.API.Models.Entities
{
    public sealed class ChromaQueryRequest
    {
        [JsonPropertyName("query_embeddings")]
        public IReadOnlyList<IReadOnlyList<float>> QueryEmbeddings { get; set; }
            = [];

        [JsonPropertyName("n_results")]
        public int NResults { get; set; }

        [JsonPropertyName("include")]
        public string[] Include { get; set; } = [];
    }
}
