using GroqExample2.Models;
using Microsoft.AspNetCore.Mvc;

namespace GroqExample2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class ChatController : Controller
    {
        private readonly GroqService s;

        public ChatController(GroqService s)
        {
            this.s = s;
        }

        [HttpPost("ask")]
        public async Task<IActionResult> Ask([FromBody] ChatRequest request)
        {
            var answer = await s.AskGroq(request.Question);
            return Ok(new { answer });
        }
        public class ChatRequest
        {
            public string Question { get; set; } = "";
        }

    }
}
