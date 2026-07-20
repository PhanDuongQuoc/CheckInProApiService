using CheckInProApiService.DTOs.ChatBoxAIDTO;
using CheckInProApiService.Services.ChatBoxAIService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CheckInProApiService.Controllers.ChatBoxAICon
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChatBoxAIController : ControllerBase
    {
        private readonly ChatBoxAIService _service;

        public ChatBoxAIController(ChatBoxAIService service)
        {
            _service = service;

        }

        [Authorize]

        [HttpPost("chatboxAI")]

        public async Task<IActionResult> Send([FromBody] ChatBoxMessageRequest request)
        {

            var result = await _service.Ask(request.Message);


            return Ok(new
            {
                ChatBox = result
            });
        }
    }

}