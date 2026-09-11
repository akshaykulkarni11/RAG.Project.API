namespace RAG.Project.API.Helpers.Interfaces
{
    public interface ITextChunker
    {
        IReadOnlyList<string> Chunk(string text);
    }
}
