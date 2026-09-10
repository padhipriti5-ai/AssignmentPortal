using AssignmentPortal.API.Interfaces;
using System.Text;
using System.Text.Json;

namespace AssignmentPortal.API.Services
{
    public class GeminiService : IAIService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public GeminiService(
            HttpClient httpClient,
            IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<AIReviewResult> ReviewAssignmentAsync(
            string assignmentTitle,
            string assignmentDescription,
            decimal totalMarks,
            string studentSubmission)
        {
            var apiKey = _configuration["Gemini:ApiKey"];

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                throw new Exception(
                    "Gemini API key is not configured.");
            }

            var prompt =
                "You are an academic assignment evaluator.\n\n" +

                "Evaluate the student's assignment submission " +
                "based on the assignment requirements.\n\n" +

                "Assignment Title:\n" +
                assignmentTitle + "\n\n" +

                "Assignment Description:\n" +
                assignmentDescription + "\n\n" +

                "Total Marks:\n" +
                totalMarks + "\n\n" +

                "Student Submission:\n" +
                studentSubmission + "\n\n" +

                "Evaluate the submission fairly.\n\n" +

                "Suggested marks must be between 0 and " +
                totalMarks + ".\n\n" +

                "Return ONLY valid JSON in this exact format:\n" +

                "{\"suggestedMarks\": 8, " +
                "\"feedback\": \"Your feedback here\"}";

            var requestBody = new
            {
                model = "gemini-3.8-flash",
                input = prompt,
                store = false,

                response_format = new
                {
                    type = "text",
                    mime_type = "application/json",

                    schema = new
                    {
                        type = "object",

                        properties = new
                        {
                            suggestedMarks = new
                            {
                                type = "number"
                            },

                            feedback = new
                            {
                                type = "string"
                            }
                        },

                        required = new[]
                        {
                            "suggestedMarks",
                            "feedback"
                        }
                    }
                }
            };

            var json = JsonSerializer.Serialize(requestBody);

            using var request = new HttpRequestMessage(
                HttpMethod.Post,
                "https://generativelanguage.googleapis.com/v1/interactions");

            request.Headers.Add(
                "x-goog-api-key",
                apiKey);

            request.Content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json");

            var response = await _httpClient.SendAsync(request);

            var responseContent =
                await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception(
                    $"Gemini API Error: {responseContent}");
            }

            using var document =
                JsonDocument.Parse(responseContent);

            var steps = document.RootElement
                .GetProperty("steps");

            foreach (var step in steps.EnumerateArray())
            {
                if (step.GetProperty("type").GetString()
                    == "model_output")
                {
                    var content =
                        step.GetProperty("content");

                    foreach (var item in content.EnumerateArray())
                    {
                        if (item.GetProperty("type").GetString()
                            == "text")
                        {
                            var text = item
                                .GetProperty("text")
                                .GetString();

                            if (string.IsNullOrWhiteSpace(text))
                            {
                                throw new Exception(
                                    "Gemini returned empty AI review.");
                            }

                            var result =
                                JsonSerializer.Deserialize<AIReviewResult>(
                                    text,
                                    new JsonSerializerOptions
                                    {
                                        PropertyNameCaseInsensitive = true
                                    });

                            if (result == null)
                            {
                                throw new Exception(
                                    "Could not read AI review result.");
                            }

                            if (result.SuggestedMarks < 0)
                            {
                                result.SuggestedMarks = 0;
                            }

                            if (result.SuggestedMarks > totalMarks)
                            {
                                result.SuggestedMarks = totalMarks;
                            }

                            return result;
                        }
                    }
                }
            }

            throw new Exception(
                "Gemini returned an empty response.");
        }
    }
}