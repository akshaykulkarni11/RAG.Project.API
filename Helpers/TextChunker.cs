using RAG.Project.API.Helpers.Interfaces;

namespace RAG.Project.API.Helpers
{
    public class TextChunker : ITextChunker
    {
        private readonly int _chunkSize;
        private readonly int _overlap;

        public TextChunker(
            int chunkSize = 1000,
            int overlap = 200)
        {
            _chunkSize = chunkSize;
            _overlap = overlap;
        }

        public IReadOnlyList<string> Chunk(string text)
        {
            var chunks = new List<string>();

            if (string.IsNullOrWhiteSpace(text))
                return chunks;

            var start = 0;

            while (start < text.Length)
            {
                var length = Math.Min(
                    _chunkSize,
                    text.Length - start);

                var chunk = text.Substring(start, length);

                chunks.Add(chunk);

                start += _chunkSize - _overlap;
            }

            return chunks;
        }
    }
}
