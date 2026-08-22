namespace SceneSense.Application.Interfaces.Services;

public interface ISceneUnderstandingService
{
    /// <summary>
    /// Analyzes a scene thumbnail image and returns a natural language description.
    /// </summary>
    /// <param name="imagePath">Absolute path to the thumbnail image on disk.</param>
    /// <returns>A textual description of the scene content.</returns>
    Task<string> GenerateSceneDescriptionAsync(string imagePath);
}
