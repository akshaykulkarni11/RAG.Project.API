using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.AI;
using RAG.Project.API.Models.Entities;
using RAG.Project.API.Services.Interfaces;

namespace RAG.Project.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatController : ControllerBase
    {
        private readonly IChatService _chatService;

        public ChatController(IChatService chatService)
        {
            _chatService = chatService;
        }

        [HttpPost]
        public async Task<IActionResult> Chat(AskRequestDto request, CancellationToken cancellationToken)
        {
            var answer = await _chatService.AskAsync(
                request.Message,
                cancellationToken);

            return Ok(new AskResponseDto
            {
                Answer = answer
            });
        }
    }
}
