using GroqExample2.Models;
using Microsoft.AspNetCore.Mvc;

namespace GroqExample2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatController : ControllerBase
    {
        private readonly GroqService _groqService;

        public ChatController(GroqService groqService)
        {
            _groqService = groqService;
        }

        [HttpPost("ask")]
        public async Task<IActionResult> Ask([FromBody] ChatRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Question))
            {
                return BadRequest("Please enter a question.");
            }

            try
            {
                var answer = await _groqService.AskGroq(request.Question);

                return Ok(new { answer });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = ex.Message
                });
            }
        }
    }

    public class ChatRequest
    {
        public string Question { get; set; } = "";
    }
    }