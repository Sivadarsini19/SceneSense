using Microsoft.AspNetCore.Mvc;
using SceneSense.Application.DTOs;
using SceneSense.Application.Interfaces.Services;

namespace SceneSense.API.Controllers;

[ApiController]
[Route("api/transcripts")]
[Produces("application/json")]
public class TranscriptSegmentsController : ControllerBase
{
    private readonly ITranscriptSegmentService _transcriptService;

    public TranscriptSegmentsController(ITranscriptSegmentService transcriptService) =>
        _transcriptService = transcriptService;

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(TranscriptSegmentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var segment = await _transcriptService.GetByIdAsync(id);
        return segment is null ? NotFound() : Ok(segment);
    }

    [HttpGet("video/{videoId:guid}")]
    [ProducesResponseType(typeof(IEnumerable<TranscriptSegmentResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByVideo(Guid videoId) =>
        Ok(await _transcriptService.GetByVideoIdAsync(videoId));

    [HttpGet("scene/{sceneId:guid}")]
    [ProducesResponseType(typeof(IEnumerable<TranscriptSegmentResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByScene(Guid sceneId) =>
        Ok(await _transcriptService.GetBySceneIdAsync(sceneId));
}
