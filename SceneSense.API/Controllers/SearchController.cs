using Microsoft.AspNetCore.Mvc;
using SceneSense.Application.DTOs;
using SceneSense.Application.Interfaces.Services;

namespace SceneSense.API.Controllers;

[ApiController]
[Route("api/search")]
[Produces("application/json")]
public class SearchController : ControllerBase
{
    private readonly ISceneSearchService _sceneSearchService;

    public SearchController(ISceneSearchService sceneSearchService) => _sceneSearchService = sceneSearchService;

    [HttpGet("scenes")]
    [ProducesResponseType(typeof(IEnumerable<SceneSearchResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> SearchScenes([FromQuery] string? query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return BadRequest(new { error = "Query must not be empty." });

        var results = await _sceneSearchService.SearchAsync(query);
        return Ok(results);
    }
}
