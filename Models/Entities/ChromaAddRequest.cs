using System.Text.Json.Serialization;

namespace RAG.Project.API.Models.Entities
{
    public sealed class ChromaAddRequest
    {
        [JsonPropertyName("ids")]
        public List<string> Ids { get; set; } = [];

        [JsonPropertyName("embeddings")]
        public List<float[]> Embeddings { get; set; } = [];

        [JsonPropertyName("documents")]
        public List<string> Documents { get; set; } = [];

        [JsonPropertyName("metadatas")]
        public List<Dictionary<string, object>> Metadatas { get; set; } = [];
    }
}
