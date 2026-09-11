using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RAG.Project.API.Models.Entities;
using RAG.Project.API.Services.Interfaces;

namespace RAG.Project.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DocumentsController : ControllerBase
    {
        private readonly IIngestionService _ingestionService;

        public DocumentsController(
            IIngestionService ingestionService)
        {
            _ingestionService = ingestionService;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> Upload(IFormFile file, CancellationToken cancellationToken)
        {
            if (file == null || file.Length == 0)
                return BadRequest("File is empty.");

            await using var stream = file.OpenReadStream();

            if (Path.GetExtension(file.FileName)
                .Equals(".pdf", StringComparison.OrdinalIgnoreCase))
            {
                await _ingestionService.IngestPdfAsync(
                    stream,
                    file.FileName,
                    cancellationToken);
            }
            else
            {
                using var reader = new StreamReader(stream);

                var text = await reader.ReadToEndAsync(
                    cancellationToken);

                await _ingestionService.IngestTextAsync(
                    text,
                    file.FileName,
                    cancellationToken);
            }

            return Ok(new UploadResponseDto
            {
                Message = "Document ingested successfully."
            });
        }
    }
}
