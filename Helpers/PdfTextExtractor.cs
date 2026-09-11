using RAG.Project.API.Helpers.Interfaces;
using System.Text;
using UglyToad.PdfPig;

namespace RAG.Project.API.Helpers
{
    public class PdfTextExtractor : IPdfTextExtractor
    {
        public Task<string> ExtractAsync(Stream pdfStream, CancellationToken cancellationToken = default)
        {
            using var document = PdfDocument.Open(pdfStream);

            var text = new StringBuilder();

            foreach (var page in document.GetPages())
            {
                cancellationToken.ThrowIfCancellationRequested();

                text.AppendLine(page.Text);
            }

            return Task.FromResult(text.ToString());
        }
    }
}
