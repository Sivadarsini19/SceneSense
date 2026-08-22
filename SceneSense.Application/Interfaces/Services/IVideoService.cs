using Microsoft.AspNetCore.Http;
using SceneSense.Application.DTOs;

namespace SceneSense.Application.Interfaces.Services;

public interface IVideoService
{
    Task<VideoResponse> UploadVideoAsync(IFormFile file, string title);
    Task<VideoResponse> UploadVideoFromUrlAsync(CreateVideoFromUrlRequest request);
    Task<VideoResponse> CreateVideoFromSourceAsync(CreateVideoFromSourceRequest request);
    Task<IEnumerable<VideoResponse>> GetAllVideosAsync();
    Task<VideoResponse?> GetVideoByIdAsync(Guid id);
    Task<VideoFileResponse?> GetVideoFileAsync(Guid id);
    Task<VideoSummaryResponse?> GetVideoSummaryAsync(Guid id, bool regenerate = false);
    Task<VideoResponse?> UpdateVideoTitleAsync(Guid id, UpdateVideoRequest request);
    Task<bool> DeleteVideoAsync(Guid id);
    Task<VideoResponse?> ResolveVideoAsync(Guid id);
    Task<VideoStatusResponse?> StartProcessingAsync(Guid id);
    Task<VideoStatusResponse?> GetVideoStatusAsync(Guid id);
}
