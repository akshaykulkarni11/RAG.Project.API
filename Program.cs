using Microsoft.Extensions.AI;
using Microsoft.SemanticKernel;
using RAG.Project.API.Helpers;
using RAG.Project.API.Helpers.Interfaces;
using RAG.Project.API.Services;
using RAG.Project.API.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// ========================================
// Controllers + Swagger
// ========================================

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ========================================
// AI Configuration
// ========================================

var ollamaEndpoint =
    builder.Configuration["AI:OllamaEndpoint"]
    ?? "http://ollama:11434";

var chatModel =
    builder.Configuration["AI:ChatModel"]
    ?? "llama3.2";

var embeddingModel =
    builder.Configuration["AI:EmbeddingModel"]
    ?? "nomic-embed-text";

// ========================================
// Semantic Kernel
// ========================================

var kernel = KernelFactory.Create(
    ollamaEndpoint,
    chatModel,
    embeddingModel);

builder.Services.AddSingleton(kernel);

// ========================================
// Embedding Generator
// ========================================

//builder.Services.AddSingleton<
//    IEmbeddingGenerator<string, Embedding<float>>>(
//    sp =>
//    {
//        var kernel = sp.GetRequiredService<Kernel>();

//        return kernel.GetRequiredService<
//            IEmbeddingGenerator<string, Embedding<float>>>();
//    });

// ========================================
// Application Services
// ========================================

//builder.Services.AddScoped<IEmbeddingService, EmbeddingService>();
builder.Services.AddHttpClient<IEmbeddingService, EmbeddingService>(
    (sp, client) =>
    {
        var configuration =
            sp.GetRequiredService<IConfiguration>();

        var endpoint =
            configuration["AI:OllamaEndpoint"]
            ?? "http://ollama:11434";

        client.BaseAddress =
            new Uri(endpoint.TrimEnd('/') + "/");
    });

builder.Services.AddHttpClient<
    IOllamaChatService,
    OllamaChatService>((sp, client) =>
    {
        var configuration =
            sp.GetRequiredService<IConfiguration>();

        var endpoint =
            configuration["AI:OllamaEndpoint"]
            ?? "http://ollama:11434";

        client.BaseAddress =
            new Uri(endpoint.TrimEnd('/') + "/");
    });

builder.Services.AddScoped<
    IPdfTextExtractor,
    PdfTextExtractor>();

builder.Services.AddSingleton<
    ITextChunker,
    TextChunker>();

builder.Services.AddScoped<
    IIngestionService,
    IngestionService>();

builder.Services.AddScoped<
    IChatService,
    ChatService>();

// ========================================
// ChromaDB
// ========================================

builder.Services.AddHttpClient<
    IVectorStoreService,
    ChromaVectorStoreService>((sp, client) =>
    {
        var configuration =
            sp.GetRequiredService<IConfiguration>();

        var endpoint =
            configuration["Chroma:Endpoint"]
            ?? "http://chromadb:8000";

        client.BaseAddress =
            new Uri(endpoint.TrimEnd('/') + "/");
    });

// ========================================
// Build Application
// ========================================

var app = builder.Build();

// ========================================
// Swagger
// ========================================

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// HTTPS redirection disabled because
// Docker is exposing HTTP on port 8080.
// app.UseHttpsRedirection();

// ========================================
// Controllers
// ========================================

app.MapControllers();

app.Run();