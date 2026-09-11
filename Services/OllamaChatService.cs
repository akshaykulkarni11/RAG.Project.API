using RAG.Project.API.Services.Interfaces;
using System.Text.Json.Serialization;

namespace RAG.Project.API.Services
{
    public sealed class OllamaChatService : IOllamaChatService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public OllamaChatService(
            HttpClient httpClient,
            IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<string> ChatAsync(
            string prompt,
            CancellationToken cancellationToken = default)
        {
            var model =
                _configuration["AI:ChatModel"]
                ?? "llama3.2";

            var request = new OllamaChatRequest
            {
                Model = model,
                Stream = false,
                Messages =
                [
                    new OllamaMessage
                {
                    Role = "user",
                    Content = prompt
                }
                ]
            };

            var response = await _httpClient.PostAsJsonAsync(
                "api/chat",
                request,
                cancellationToken);

            response.EnsureSuccessStatusCode();

            var result =
                await response.Content.ReadFromJsonAsync<OllamaChatResponse>(
                    cancellationToken: cancellationToken);

            return result?.Message?.Content
                ?? throw new InvalidOperationException(
                    "Ollama returned an empty response.");
        }

        private sealed class OllamaChatRequest
        {
            [JsonPropertyName("model")]
            public string Model { get; set; } = default!;

            [JsonPropertyName("messages")]
            public List<OllamaMessage> Messages { get; set; } = [];

            [JsonPropertyName("stream")]
            public bool Stream { get; set; }
        }

        private sealed class OllamaMessage
        {
            [JsonPropertyName("role")]
            public string Role { get; set; } = default!;

            [JsonPropertyName("content")]
            public string Content { get; set; } = default!;
        }

        private sealed class OllamaChatResponse
        {
            [JsonPropertyName("message")]
            public OllamaMessage? Message { get; set; }
        }
    }
}
