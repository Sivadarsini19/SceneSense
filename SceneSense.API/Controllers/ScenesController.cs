using Microsoft.AspNetCore.Mvc;
using SceneSense.Application.Interfaces.Services;

namespace SceneSense.API.Controllers;

[ApiController]
[Route("api/scenes")]
public class ScenesController : ControllerBase
{
    private readonly ISceneService _sceneService;

    public ScenesController(ISceneService sceneService) => _sceneService = sceneService;

    [HttpGet("{sceneId:guid}")]
    public async Task<IActionResult> GetById(Guid sceneId)
    {
        var scene = await _sceneService.GetByIdAsync(sceneId);
        return scene is null ? NotFound() : Ok(scene);
    }

    [HttpGet("{sceneId:guid}/clip")]
    [Produces("video/mp4")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(FileStreamResult))]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetClip(Guid sceneId)
    {
        var clip = await _sceneService.GetClipAsync(sceneId);
        if (clip is null)
            return NotFound();

        return PhysicalFile(clip.FilePath, "video/mp4", enableRangeProcessing: true);
    }

    [HttpGet("{sceneId:guid}/download")]
    public async Task<IActionResult> Download(Guid sceneId)
    {
        var clip = await _sceneService.GetClipAsync(sceneId);
        if (clip is null) return NotFound();
        return PhysicalFile(clip.FilePath, "video/mp4", clip.DownloadFileName, enableRangeProcessing: true);
    }
}
