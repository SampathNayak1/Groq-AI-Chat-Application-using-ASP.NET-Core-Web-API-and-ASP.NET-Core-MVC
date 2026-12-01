using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SWebApp1.Models;

namespace Groqapi2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatController : ControllerBase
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
