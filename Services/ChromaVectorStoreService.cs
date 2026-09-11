using RAG.Project.API.Models.DTOs;
using RAG.Project.API.Models.Entities;
using RAG.Project.API.Services.Interfaces;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace RAG.Project.API.Services
{


    public sealed class ChromaVectorStoreService : IVectorStoreService
    {
        private readonly HttpClient _httpClient;
        private readonly IEmbeddingService _embeddingService;
        private readonly IConfiguration _configuration;

        private readonly string _collectionName;

        private string? _collectionId;

        private const string Tenant = "default_tenant";
        private const string Database = "default_database";

        public ChromaVectorStoreService(
            HttpClient httpClient,
            IEmbeddingService embeddingService,
            IConfiguration configuration)
        {
            _httpClient = httpClient;
            _embeddingService = embeddingService;
            _configuration = configuration;

            _collectionName =
                configuration["Chroma:CollectionName"]
                ?? "documents";
        }

        public async Task AddAsync(
            IEnumerable<DocumentChunk> chunks,
            CancellationToken cancellationToken = default)
        {
            var chunkList = chunks.ToList();

            if (chunkList.Count == 0)
                return;

            var collectionId =
                await GetOrCreateCollectionAsync(cancellationToken);

            var ids = new List<string>();
            var embeddings = new List<float[]>();
            var documents = new List<string>();
            var metadatas =
                new List<Dictionary<string, object>>();

            foreach (var chunk in chunkList)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var embedding =
                    await _embeddingService.GenerateEmbeddingAsync(
                        chunk.Content,
                        cancellationToken);

                ids.Add(chunk.Id);

                embeddings.Add(
                    embedding.ToArray());

                documents.Add(chunk.Content);

                metadatas.Add(new Dictionary<string, object>
                {
                    ["documentId"] = chunk.DocumentId,
                    ["fileName"] = chunk.FileName,
                    ["chunkIndex"] = chunk.ChunkIndex
                });
            }

            var request = new ChromaAddRequest
            {
                Ids = ids,
                Embeddings = embeddings,
                Documents = documents,
                Metadatas = metadatas
            };

            var url =
                $"api/v2/tenants/{Tenant}" +
                $"/databases/{Database}" +
                $"/collections/{collectionId}/add";

            var response =
                await _httpClient.PostAsJsonAsync(
                    url,
                    request,
                    cancellationToken);

            var body = await response.Content.ReadAsStringAsync(
                cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException(
                    $"Chroma add failed. " +
                    $"Status: {(int)response.StatusCode} " +
                    $"{response.StatusCode}. " +
                    $"Response: {body}");
            }
        }

        public async Task<IReadOnlyList<DocumentChunk>> SearchAsync(
            string query,
            int topK = 5,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(query))
                return [];

            var collectionId =
                await GetOrCreateCollectionAsync(cancellationToken);

            var queryEmbedding =
                await _embeddingService.GenerateEmbeddingAsync(
                    query,
                    cancellationToken);

            var request = new ChromaQueryRequest
            {
                QueryEmbeddings =
                [
                    queryEmbedding.ToArray()
                ],

                NResults = topK,

                Include =
                [
                    "documents",
                "metadatas",
                "distances"
                ]
            };

            var url =
                $"api/v2/tenants/{Tenant}" +
                $"/databases/{Database}" +
                $"/collections/{collectionId}/query";

            var response =
                await _httpClient.PostAsJsonAsync(
                    url,
                    request,
                    cancellationToken);

            var body = await response.Content.ReadAsStringAsync(
                cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException(
                    $"Chroma query failed. " +
                    $"Status: {(int)response.StatusCode} " +
                    $"{response.StatusCode}. " +
                    $"Response: {body}");
            }

            var result =
                JsonSerializer.Deserialize<ChromaQueryResponse>(
                    body,
                    JsonOptions);

            if (result?.Documents == null ||
                result.Documents.Count == 0)
            {
                return [];
            }

            var documents = result.Documents[0];

            var metadatas =
                result.Metadatas != null &&
                result.Metadatas.Count > 0
                    ? result.Metadatas[0]
                    : [];

            var results = new List<DocumentChunk>();

            for (var i = 0; i < documents.Count; i++)
            {
                var metadata =
                    i < metadatas.Count
                        ? metadatas[i]
                        : new Dictionary<string, JsonElement>();

                results.Add(new DocumentChunk
                {
                    Id = GetString(metadata, "id")
                          ?? Guid.NewGuid().ToString(),

                    DocumentId =
                        GetString(metadata, "documentId")
                        ?? string.Empty,

                    FileName =
                        GetString(metadata, "fileName")
                        ?? string.Empty,

                    ChunkIndex =
                        GetInt(metadata, "chunkIndex"),

                    Content = documents[i]
                });
            }

            return results;
        }

        private async Task<string> GetOrCreateCollectionAsync(
            CancellationToken cancellationToken)
        {
            if (!string.IsNullOrWhiteSpace(_collectionId))
                return _collectionId;

            var encodedName =
                Uri.EscapeDataString(_collectionName);

            var collectionUrl =
                $"api/v2/tenants/{Tenant}" +
                $"/databases/{Database}" +
                $"/collections/{encodedName}";

            // Try to get existing collection.
            var getResponse =
                await _httpClient.GetAsync(
                    collectionUrl,
                    cancellationToken);

            if (getResponse.IsSuccessStatusCode)
            {
                var existing =
                    await getResponse.Content
                        .ReadFromJsonAsync<ChromaCollection>(
                            cancellationToken);

                if (existing != null &&
                    !string.IsNullOrWhiteSpace(existing.Id))
                {
                    _collectionId = existing.Id;

                    return _collectionId;
                }
            }

            // Create collection.
            var createUrl =
                $"api/v2/tenants/{Tenant}" +
                $"/databases/{Database}/collections";

            var createRequest = new
            {
                name = _collectionName,

                metadata = new Dictionary<string, object>
                {
                    ["description"] = "RAG documents"
                },

                get_or_create = true
            };

            var createResponse =
                await _httpClient.PostAsJsonAsync(
                    createUrl,
                    createRequest,
                    cancellationToken);

            var body =
                await createResponse.Content.ReadAsStringAsync(
                    cancellationToken);

            if (!createResponse.IsSuccessStatusCode)
            {
                throw new HttpRequestException(
                    $"Chroma collection creation failed. " +
                    $"Status: {(int)createResponse.StatusCode} " +
                    $"{createResponse.StatusCode}. " +
                    $"Response: {body}");
            }

            var collection =
                JsonSerializer.Deserialize<ChromaCollection>(
                    body,
                    JsonOptions);

            if (collection == null ||
                string.IsNullOrWhiteSpace(collection.Id))
            {
                throw new InvalidOperationException(
                    "Chroma did not return a collection ID.");
            }

            _collectionId = collection.Id;

            return _collectionId;
        }

        private static string? GetString(
            Dictionary<string, JsonElement> metadata,
            string key)
        {
            if (!metadata.TryGetValue(key, out var value))
                return null;

            return value.ValueKind switch
            {
                JsonValueKind.String => value.GetString(),
                _ => value.ToString()
            };
        }

        private static int GetInt(
            Dictionary<string, JsonElement> metadata,
            string key)
        {
            if (!metadata.TryGetValue(key, out var value))
                return 0;

            if (value.ValueKind == JsonValueKind.Number &&
                value.TryGetInt32(out var number))
            {
                return number;
            }

            return int.TryParse(
                value.ToString(),
                out var result)
                ? result
                : 0;
        }

        private static readonly JsonSerializerOptions JsonOptions =
            new()
            {
                PropertyNameCaseInsensitive = true
            };
    }

}
