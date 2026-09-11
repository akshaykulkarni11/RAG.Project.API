using Microsoft.Extensions.AI;
using RAG.Project.API.Services.Interfaces;
using System.Reflection.Emit;
using System.Text.Json.Serialization;

namespace RAG.Project.API.Services
{
    public sealed class EmbeddingService : IEmbeddingService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public EmbeddingService(
            HttpClient httpClient,
            IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<IReadOnlyList<float>> GenerateEmbeddingAsync(
            string text,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                throw new ArgumentException(
                    "Text cannot be empty.",
                    nameof(text));
            }

            var model =
                _configuration["AI:EmbeddingModel"]
                ?? "nomic-embed-text";

            var request = new OllamaEmbeddingRequest
            {
                Model = model,
                Input = text
            };

            var response = await _httpClient.PostAsJsonAsync(
                "api/embed",
                request,
                cancellationToken);

            response.EnsureSuccessStatusCode();

            var result =
                await response.Content.ReadFromJsonAsync<
                    OllamaEmbeddingResponse>(
                    cancellationToken: cancellationToken);

            if (result?.Embeddings == null ||
                result.Embeddings.Count == 0)
            {
                throw new InvalidOperationException(
                    "Ollama returned no embedding.");
            }

            return result.Embeddings[0];
        }

        private sealed class OllamaEmbeddingRequest
        {
            [JsonPropertyName("model")]
            public string Model { get; set; } = default!;

            [JsonPropertyName("input")]
            public string Input { get; set; } = default!;
        }

        private sealed class OllamaEmbeddingResponse
        {
            [JsonPropertyName("embeddings")]
            public List<List<float>> Embeddings { get; set; } = [];
        }
    }
}
