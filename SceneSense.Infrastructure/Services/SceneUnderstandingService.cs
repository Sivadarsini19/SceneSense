using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using SceneSense.Application.Interfaces.Services;

namespace SceneSense.Infrastructure.Services;

public class SceneUnderstandingService : ISceneUnderstandingService
{
    private const string RouterEndpoint = "https://router.huggingface.co/v1/chat/completions";

    private readonly HttpClient _httpClient;
    private readonly string _apiToken;
    private readonly string _model;

    public SceneUnderstandingService(IHttpClientFactory httpClientFactory, IConfiguration configuration)
    {
        _httpClient = httpClientFactory.CreateClient("HuggingFace");
        _apiToken = configuration["HuggingFace:ApiToken"]
            ?? throw new InvalidOperationException("HuggingFace:ApiToken is not configured.");
        _model = configuration["HuggingFace:Model"]
            ?? "google/gemma-4-26B-A4B-it";
    }

    public async Task<string> GenerateSceneDescriptionAsync(string imagePath)
    {
        if (!File.Exists(imagePath))
            throw new InvalidOperationException($"Thumbnail not found at path: {imagePath}");

        var imageBytes = await File.ReadAllBytesAsync(imagePath);
        var base64Image = Convert.ToBase64String(imageBytes);
        var dataUrl = $"data:image/jpeg;base64,{base64Image}";

        // Hugging Face Inference Providers router — OpenAI-compatible chat completions.
        // Multimodal content: image_url part followed by text prompt.
        var requestBody = new
        {
            model = _model,
            messages = new[]
            {
                new
                {
                    role = "user",
                    content = new object[]
                    {
                        new { type = "image_url", image_url = new { url = dataUrl } },
                        new { type = "text",      text = "Describe what is visible in this image in one concise sentence." }
                    }
                }
            },
            max_tokens = 80,
            thinking = false
        };

        var json = JsonSerializer.Serialize(requestBody);

        using var request = new HttpRequestMessage(HttpMethod.Post, RouterEndpoint);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiToken);
        request.Content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _httpClient.SendAsync(request);
        var responseBody = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException(
                $"Hugging Face Inference Providers error ({(int)response.StatusCode}): {responseBody}");

        using var doc = JsonDocument.Parse(responseBody);
        var root = doc.RootElement;

        if (!root.TryGetProperty("choices", out var choices)
            || choices.GetArrayLength() == 0
            || !choices[0].TryGetProperty("message", out var message))
        {
            throw new InvalidOperationException(
                $"Unexpected Hugging Face response format: {responseBody}");
        }

        // content as plain string
        if (message.TryGetProperty("content", out var content))
        {
            if (content.ValueKind == JsonValueKind.String)
            {
                var caption = content.GetString();
                if (!string.IsNullOrWhiteSpace(caption))
                    return caption.Trim();
            }

            // content as array of parts — find the first text part
            if (content.ValueKind == JsonValueKind.Array)
            {
                foreach (var part in content.EnumerateArray())
                {
                    if (part.TryGetProperty("text", out var textElement))
                    {
                        var caption = textElement.GetString();
                        if (!string.IsNullOrWhiteSpace(caption))
                            return caption.Trim();
                    }
                }
            }
        }

        // Fallback: some thinking models emit content=null and place the final
        // answer at the end of the reasoning field after the last newline block.
        if (message.TryGetProperty("reasoning", out var reasoning)
            && reasoning.ValueKind == JsonValueKind.String)
        {
            var reasoningText = reasoning.GetString() ?? string.Empty;
            // The final answer follows the last double-newline separator.
            var lastBlock = reasoningText
                .Split(["\n\n"], StringSplitOptions.RemoveEmptyEntries)
                [^1]
                .Trim();
            if (!string.IsNullOrWhiteSpace(lastBlock))
                return lastBlock;
        }

        throw new InvalidOperationException(
            $"Unexpected Hugging Face response format: {responseBody}");
    }
}
