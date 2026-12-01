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
            // Read API key from User Secrets
            var apiKey = sobj["Groq:ApiKey"];

            // Check API key
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                throw new Exception("Groq API Key is missing!");
            }

            // Diagnostic information (never print the actual key)
            Console.WriteLine("API Key Exists: " + !string.IsNullOrWhiteSpace(apiKey));
            Console.WriteLine("API Key Length: " + apiKey.Length);

            var requestBody = new
            {
                model = "openai/gpt-oss-120b",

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

            using var request = new HttpRequestMessage(
                HttpMethod.Post,
                "https://api.groq.com/openai/v1/chat/completions");

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", apiKey.Trim());

            request.Content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json");

            var response = await obj.SendAsync(request);

            var responseJson =
                await response.Content.ReadAsStringAsync();

            // Check Groq API response
            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine("Groq Status: " + response.StatusCode);
                Console.WriteLine("Groq Error: " + responseJson);

                throw new Exception(
                    $"Groq API Error: {response.StatusCode} - {responseJson}");
            }

            using var document = JsonDocument.Parse(responseJson);

            return document.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString() ?? "";
        }
    }
}