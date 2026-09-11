using System.Text.Json;
using System.Text.Json.Serialization;

namespace RAG.Project.API.Models.Entities
{
    public sealed class ChromaQueryResponse
    {
        [JsonPropertyName("documents")]
        public List<List<string>>? Documents { get; set; }

        [JsonPropertyName("metadatas")]
        public List<List<Dictionary<string, JsonElement>>>? Metadatas { get; set; }

        [JsonPropertyName("distances")]
        public List<List<float>>? Distances { get; set; }
    }
}
