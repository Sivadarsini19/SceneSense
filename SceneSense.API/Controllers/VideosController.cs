using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using SceneSense.Application.DTOs;
using SceneSense.Application.Interfaces.Services;

namespace SceneSense.API.Controllers;

public class UploadVideoRequest
{
    public IFormFile File { get; set; } = null!;
    public string Title { get; set; } = string.Empty;
}

[ApiController]
[Route("api/videos")]
[Produces("application/json")]
public class VideosController : ControllerBase
{
    private static readonly FileExtensionContentTypeProvider ContentTypes = CreateContentTypeProvider();
    private readonly IVideoService _videoService;
    private readonly ISceneService _sceneService;

    public VideosController(IVideoService videoService, ISceneService sceneService)
    {
        _videoService = videoService;
        _sceneService = sceneService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(VideoResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Upload([FromForm] UploadVideoRequest request)
    {
        if (request.File is null || request.File.Length == 0)
            return BadRequest(new { error = "A video file is required." });

        var result = await _videoService.UploadVideoAsync(request.File, request.Title);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPost("from-url")]
    [ProducesResponseType(typeof(VideoResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UploadFromUrl([FromBody] CreateVideoFromUrlRequest request)
    {
        var result = await _videoService.UploadVideoFromUrlAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPost("source")]
    [ProducesResponseType(typeof(VideoResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateFromSource([FromBody] CreateVideoFromSourceRequest request)
    {
        var result = await _videoService.CreateVideoFromSourceAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<VideoResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll() =>
        Ok(await _videoService.GetAllVideosAsync());

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(VideoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var video = await _videoService.GetVideoByIdAsync(id);
        return video is null ? NotFound() : Ok(video);
    }

    [HttpGet("{id:guid}/stream")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(FileStreamResult))]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Stream(Guid id)
    {
        var videoFile = await _videoService.GetVideoFileAsync(id);
        if (videoFile is null)
            return NotFound();

        if (!ContentTypes.TryGetContentType(videoFile.FilePath, out var contentType))
            contentType = "application/octet-stream";

        return PhysicalFile(videoFile.FilePath, contentType, enableRangeProcessing: true);
    }

    [HttpGet("{id:guid}/summary")]
    public async Task<IActionResult> GetSummary(Guid id)
    {
        var summary = await _videoService.GetVideoSummaryAsync(id);
        return summary is null ? NotFound() : Ok(summary);
    }

    [HttpPost("{id:guid}/summary/regenerate")]
    public async Task<IActionResult> RegenerateSummary(Guid id)
    {
        var summary = await _videoService.GetVideoSummaryAsync(id, regenerate: true);
        return summary is null ? NotFound() : Ok(summary);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(VideoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateTitle(Guid id, [FromBody] UpdateVideoRequest request)
    {
        var video = await _videoService.UpdateVideoTitleAsync(id, request);
        return video is null ? NotFound() : Ok(video);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await _videoService.DeleteVideoAsync(id);
        return deleted ? NoContent() : NotFound();
    }

    [HttpPost("{id:guid}/process")]
    [ProducesResponseType(typeof(VideoStatusResponse), StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> StartProcessing(Guid id)
    {
        var result = await _videoService.StartProcessingAsync(id);
        if (result is null) return NotFound();
        return AcceptedAtAction(nameof(GetStatus), new { id }, result);
    }

    [HttpPost("{id:guid}/resolve")]
    [ProducesResponseType(typeof(VideoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Resolve(Guid id)
    {
        var result = await _videoService.ResolveVideoAsync(id);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpGet("{id:guid}/status")]
    [ProducesResponseType(typeof(VideoStatusResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetStatus(Guid id)
    {
        var result = await _videoService.GetVideoStatusAsync(id);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpGet("{id:guid}/scenes")]
    [ProducesResponseType(typeof(IEnumerable<SceneResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetScenes(Guid id) =>
        Ok(await _sceneService.GetByVideoIdAsync(id));

    private static FileExtensionContentTypeProvider CreateContentTypeProvider()
    {
        var provider = new FileExtensionContentTypeProvider();
        provider.Mappings[".mp4"] = "video/mp4";
        provider.Mappings[".avi"] = "video/x-msvideo";
        provider.Mappings[".mov"] = "video/quicktime";
        provider.Mappings[".mkv"] = "video/x-matroska";
        return provider;
    }
}
