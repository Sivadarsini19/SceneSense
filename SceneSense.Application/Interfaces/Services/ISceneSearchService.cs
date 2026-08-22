using SceneSense.Application.DTOs;

namespace SceneSense.Application.Interfaces.Services;

public interface ISceneSearchService
{
    Task<IEnumerable<SceneSearchResponse>> SearchAsync(string query);
}
