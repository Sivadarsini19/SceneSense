using SceneSense.Application.DTOs;
using SceneSense.Application.Interfaces.Services;

namespace SceneSense.Application.Services;

public class SceneSearchService : ISceneSearchService
{
    private readonly ISceneService _sceneService;

    public SceneSearchService(ISceneService sceneService) => _sceneService = sceneService;

    public Task<IEnumerable<SceneSearchResponse>> SearchAsync(string query) =>
        _sceneService.SearchScenesAsync(query);
}
