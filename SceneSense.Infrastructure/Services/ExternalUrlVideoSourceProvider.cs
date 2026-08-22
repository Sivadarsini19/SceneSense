using SceneSense.Application.DTOs;
using SceneSense.Application.Interfaces.Services;
using SceneSense.Domain.Enums;

namespace SceneSense.Infrastructure.Services;

public sealed class ExternalUrlVideoSourceProvider : IVideoSourceProvider
{
    private readonly IHttpClientFactory _httpClientFactory;

    public ExternalUrlVideoSourceProvider(IHttpClientFactory httpClientFactory) => _httpClientFactory = httpClientFactory;

    public bool CanHandle(Uri sourceUrl) => sourceUrl.Scheme is "http" or "https";

    public Task<VideoSourceValidationResult> ValidateAsync(Uri sourceUrl, CancellationToken cancellationToken = default) =>
        Task.FromResult(sourceUrl.Scheme is "http" or "https"
            ? new VideoSourceValidationResult(true)
            : new VideoSourceValidationResult(false, "Url must be a valid HTTP or HTTPS URL."));

    public Task<VideoSourceMetadata> GetSourceMetadataAsync(Uri sourceUrl, CancellationToken cancellationToken = default) =>
        Task.FromResult(new VideoSourceMetadata(
            VideoSourceType.ExternalUrl,
            sourceUrl.ToString(),
            "External URL",
            null,
            null,
            null,
            null,
            null));

    public async Task<MediaAccessResult> ResolveMediaAsync(Uri sourceUrl, string uploadsPath, CancellationToken cancellationToken = default)
    {
        try
        {
            var client = _httpClientFactory.CreateClient();

            using var head = new HttpRequestMessage(HttpMethod.Head, sourceUrl);
            using var headResp = await client.SendAsync(head, cancellationToken);
            if (!headResp.IsSuccessStatusCode)
                return new MediaAccessResult(false, null, null, "Remote server did not respond to HEAD request.");

            var contentType = headResp.Content.Headers.ContentType?.MediaType ?? string.Empty;
            if (!contentType.StartsWith("video/", StringComparison.OrdinalIgnoreCase))
            {
                // Try to infer from the URL path extension
                var ext = Path.GetExtension(sourceUrl.AbsolutePath);
                if (string.IsNullOrWhiteSpace(ext))
                    return new MediaAccessResult(false, null, contentType, "Remote resource is not a recognized video content type.");
            }

            // Download the media to the uploads path
            var fileName = Path.GetFileName(sourceUrl.LocalPath);
            if (string.IsNullOrWhiteSpace(fileName))
                fileName = Guid.NewGuid().ToString();

            var filePath = Path.Combine(uploadsPath, fileName);
            using var resp = await client.GetAsync(sourceUrl, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
            if (!resp.IsSuccessStatusCode)
                return new MediaAccessResult(false, null, contentType, $"Failed to download remote media: {resp.StatusCode}");

            await using var outStream = File.Create(filePath);
            await using var inStream = await resp.Content.ReadAsStreamAsync(cancellationToken);
            await inStream.CopyToAsync(outStream, cancellationToken);

            return new MediaAccessResult(true, filePath, contentType);
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return new MediaAccessResult(false, null, null, "Timed out while trying to access the remote media.");
        }
        catch (Exception ex)
        {
            return new MediaAccessResult(false, null, null, ex.Message);
        }
    }
}
