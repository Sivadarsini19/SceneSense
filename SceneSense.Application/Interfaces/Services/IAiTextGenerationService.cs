namespace SceneSense.Application.Interfaces.Services;

public interface IAiTextGenerationService
{
    Task<string> GenerateTextAsync(string prompt, int maxTokens);
}
