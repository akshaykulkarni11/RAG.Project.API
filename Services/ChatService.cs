using Microsoft.SemanticKernel;
using RAG.Project.API.Services.Interfaces;

namespace RAG.Project.API.Services
{
    public class ChatService : IChatService
    {
        private readonly IVectorStoreService _vectorStore;
        private readonly IOllamaChatService _ollamaChat;

        public ChatService(
            IVectorStoreService vectorStore,
            IOllamaChatService ollamaChat)
        {
            _vectorStore = vectorStore;
            _ollamaChat = ollamaChat;
        }

        public async Task<string> AskAsync(
            string question,
            CancellationToken cancellationToken = default)
        {
            // 1. Search ChromaDB
            var chunks = await _vectorStore.SearchAsync(
                question,
                5,
                cancellationToken);

            // 2. Build context
            var context = string.Join(
                "\n\n---\n\n",
                chunks.Select(x => x.Content));

            // 3. Build RAG prompt
            var prompt = $"""
        You are a document question answering assistant.

        Answer the question using ONLY the supplied context.

        If the answer is not contained in the context,
        say that you could not find the answer in the documents.

        Context:
        {context}

        Question:
        {question}
        """;

            // 4. Send prompt directly to Ollama
            return await _ollamaChat.ChatAsync(
                prompt,
                cancellationToken);
        }
    }
}
