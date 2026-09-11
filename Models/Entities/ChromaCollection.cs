using System.Text.Json.Serialization;

namespace RAG.Project.API.Models.Entities
{
    public sealed class ChromaCollection
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;
    }
}
