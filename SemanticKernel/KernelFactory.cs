using Microsoft.SemanticKernel;

namespace RAG.Project.API.SemanticKernel
{
    #pragma warning disable SKEXP0070
    public static class KernelFactory
    {
        public static Kernel CreateKernel(
        string ollamaEndpoint,
        string chatModel)
        {
            var builder = Kernel.CreateBuilder();

            builder.AddOllamaChatCompletion(
                modelId: chatModel,
                endpoint: new Uri(ollamaEndpoint),
                serviceId: "ollama");

            return builder.Build();
        }
    }
}
