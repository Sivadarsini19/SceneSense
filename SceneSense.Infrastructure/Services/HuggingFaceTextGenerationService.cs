using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using SceneSense.Application.Interfaces.Services;

namespace SceneSense.Infrastructure.Services;

public class HuggingFaceTextGenerationService : IAiTextGenerationService
{
    private const string Endpoint = "https://router.huggingface.co/v1/chat/completions";
    private readonly HttpClient _client;
    private readonly string _token;
    private readonly string _model;

    public HuggingFaceTextGenerationService(IHttpClientFactory factory, IConfiguration configuration)
    {
        _client = factory.CreateClient("HuggingFace");
        _token = configuration["HuggingFace:ApiToken"] ?? throw new InvalidOperationException("HuggingFace:ApiToken is not configured.");
        _model = configuration["HuggingFace:Model"] ?? "google/gemma-4-26B-A4B-it";
    }

    public async Task<string> GenerateTextAsync(string prompt, int maxTokens)
    {
        var body = JsonSerializer.Serialize(new { model = _model, messages = new[] { new { role = "user", content = prompt } }, max_tokens = maxTokens, thinking = false });
        using var request = new HttpRequestMessage(HttpMethod.Post, Endpoint);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _token);
        request.Content = new StringContent(body, Encoding.UTF8, "application/json");
        using var response = await _client.SendAsync(request);
        var payload = await response.Content.ReadAsStringAsync();
        if (!response.IsSuccessStatusCode) throw new InvalidOperationException($"Hugging Face Inference Providers error ({(int)response.StatusCode}): {payload}");
        using var document = JsonDocument.Parse(payload);
        var message = document.RootElement.GetProperty("choices")[0].GetProperty("message");
        if (message.TryGetProperty("content", out var content))
        {
            if (content.ValueKind == JsonValueKind.String && !string.IsNullOrWhiteSpace(content.GetString()))
                return content.GetString()!.Trim();

            if (content.ValueKind == JsonValueKind.Array)
            {
                var text = content.EnumerateArray()
                    .Where(part => part.TryGetProperty("text", out _))
                    .Select(part => part.GetProperty("text").GetString())
                    .FirstOrDefault(value => !string.IsNullOrWhiteSpace(value));
                if (!string.IsNullOrWhiteSpace(text)) return text.Trim();
            }
        }

        if (message.TryGetProperty("reasoning", out var reasoning) && reasoning.ValueKind == JsonValueKind.String)
        {
            var blocks = reasoning.GetString()?.Split(["\n\n"], StringSplitOptions.RemoveEmptyEntries);
            if (blocks is { Length: > 0 } && !string.IsNullOrWhiteSpace(blocks[^1])) return blocks[^1].Trim();
        }

        throw new InvalidOperationException("Hugging Face returned an empty text response.");
    }
}
