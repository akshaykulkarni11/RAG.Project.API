using Microsoft.SemanticKernel;

namespace RAG.Project.API.Helpers
{
    public static class KernelFactory
    {
        public static Kernel Create(
            string ollamaEndpoint,
            string chatModel,
            string embeddingModel)
        {
            var builder = Kernel.CreateBuilder();

            builder.AddOllamaChatCompletion(
                modelId: chatModel,
                endpoint: new Uri(ollamaEndpoint),
                serviceId: "ollama-chat");

            //builder.AddOllamaEmbeddingGenerator(
            //    modelId: embeddingModel,
            //    endpoint: new Uri(ollamaEndpoint));

            return builder.Build();
        }
    }
}
