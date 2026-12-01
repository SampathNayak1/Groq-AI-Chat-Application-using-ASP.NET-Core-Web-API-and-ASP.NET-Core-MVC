using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace GroqExample2.Models
{
    public class GroqService
    {
        private readonly HttpClient obj;
        private readonly IConfiguration sobj;

        public GroqService(HttpClient obj, IConfiguration sobj)
        {
            this.obj = obj;
            this.sobj = sobj;
        }


        public async Task<string> AskGroq(string question)
        {
            var apiKey = sobj["Groq:ApiKey"];

            obj.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

            var requestBody = new
            {
                model = "openai/gpt-oss-120b",
                //model = "llama-3.3-70b-versatile",
                messages = new[]
                {
                new
                {
                    role = "user",
                    content = question
                }
            },
                temperature = 0.7,
                max_completion_tokens = 1024
            };

            var json = JsonSerializer.Serialize(requestBody);

            var content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json");

            var response = await obj.PostAsync(
                "https://api.groq.com/openai/v1/chat/completions",
                content);

            var responseJson =
                await response.Content.ReadAsStringAsync();

            response.EnsureSuccessStatusCode();

            using var document = JsonDocument.Parse(responseJson);

            return document.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString() ?? "";
        }
    }

}
}
