using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.WebUtilities;
using SceneSense.Application.DTOs;
using SceneSense.Application.Interfaces.Services;
using SceneSense.Domain.Enums;

namespace SceneSense.Infrastructure.Services;

public sealed class YouTubeVideoSourceProvider : IVideoSourceProvider
{
    private static readonly HashSet<string> Hosts = new(StringComparer.OrdinalIgnoreCase)
    {
        "youtube.com", "www.youtube.com", "m.youtube.com", "music.youtube.com", "youtu.be", "www.youtu.be"
    };

    private readonly IHttpClientFactory _httpClientFactory;

    public YouTubeVideoSourceProvider(IHttpClientFactory httpClientFactory) => _httpClientFactory = httpClientFactory;

    public bool CanHandle(Uri sourceUrl) => Hosts.Contains(sourceUrl.Host);

    public Task<VideoSourceValidationResult> ValidateAsync(Uri sourceUrl, CancellationToken cancellationToken = default)
    {
        var videoId = GetVideoId(sourceUrl);
        return Task.FromResult(videoId is null
            ? new VideoSourceValidationResult(false, "The YouTube URL does not contain a valid video identifier.")
            : new VideoSourceValidationResult(true));
    }

    public async Task<MediaAccessResult> ResolveMediaAsync(Uri sourceUrl, string uploadsPath, CancellationToken cancellationToken = default)
    {
        var videoId = GetVideoId(sourceUrl);
        if (videoId is null)
            return new MediaAccessResult(false, null, null, "The YouTube URL does not contain a valid video identifier.");

        // Attempt to use yt-dlp if available. This is a best-effort approach; if the executable
        // is not present or the process fails, we return a clear error message.
        try
        {
            var executable = FindExecutableInPath("yt-dlp");
            if (string.IsNullOrEmpty(executable))
                return new MediaAccessResult(false, null, null, "yt-dlp was not found on the system PATH. Install yt-dlp or add it to PATH to enable YouTube downloads.");

            var outputTemplate = Path.Combine(uploadsPath, $"{videoId}.%(ext)s");

            var psi = new System.Diagnostics.ProcessStartInfo
            {
                FileName = executable,
                Arguments = $"-f best[ext=mp4]/best -o \"{outputTemplate}\" {Uri.EscapeDataString(sourceUrl.ToString())}",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var process = System.Diagnostics.Process.Start(psi);
            if (process is null)
                return new MediaAccessResult(false, null, null, "Failed to start yt-dlp process. Ensure yt-dlp is accessible and runnable.");

            await process.WaitForExitAsync(cancellationToken);

            if (process.ExitCode != 0)
            {
                var error = await process.StandardError.ReadToEndAsync();
                return new MediaAccessResult(false, null, null, $"yt-dlp failed: {error}");
            }

            // Find the downloaded file (match videoId.*)
            var files = Directory.GetFiles(uploadsPath, videoId + ".*");
            var file = files.OrderByDescending(f => new FileInfo(f).Length).FirstOrDefault();
            if (file is null)
                return new MediaAccessResult(false, null, null, "yt-dlp did not produce an output file.");

            return new MediaAccessResult(true, file, null);
        }
        catch (Exception ex)
        {
            return new MediaAccessResult(false, null, null, ex.Message);
        }
    }

    private static string? FindExecutableInPath(string name)
    {
        var pathEnv = Environment.GetEnvironmentVariable("PATH") ?? string.Empty;
        var paths = pathEnv.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries);
        var candidates = new List<string>();
        if (OperatingSystem.IsWindows())
        {
            candidates.Add(name + ".exe");
            candidates.Add(name + ".bat");
            candidates.Add(name + ".cmd");
        }
        else
        {
            candidates.Add(name);
        }

        foreach (var dir in paths)
        {
            foreach (var candidate in candidates)
            {
                try
                {
                    var full = Path.Combine(dir, candidate);
                    if (File.Exists(full))
                        return full;
                }
                catch { }
            }
        }

        return null;
    }

    public async Task<VideoSourceMetadata> GetSourceMetadataAsync(Uri sourceUrl, CancellationToken cancellationToken = default)
    {
        var videoId = GetVideoId(sourceUrl)
            ?? throw new InvalidOperationException("The YouTube URL does not contain a valid video identifier.");

        var title = default(string);
        var thumbnailUrl = $"https://i.ytimg.com/vi/{Uri.EscapeDataString(videoId)}/hqdefault.jpg";
        var channelName = default(string);

        // YouTube's public oEmbed endpoint exposes presentation metadata without
        // downloading, bypassing, or resolving the underlying media stream.
        try
        {
            var client = _httpClientFactory.CreateClient("YouTubeMetadata");
            var endpoint = $"https://www.youtube.com/oembed?url={Uri.EscapeDataString(sourceUrl.ToString())}&format=json";
            using var response = await client.GetAsync(endpoint, cancellationToken);
            if (response.IsSuccessStatusCode)
            {
                await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
                var oEmbed = await JsonSerializer.DeserializeAsync<YouTubeOEmbedResponse>(stream, cancellationToken: cancellationToken);
                title = oEmbed?.Title;
                thumbnailUrl = oEmbed?.ThumbnailUrl ?? thumbnailUrl;
                channelName = oEmbed?.AuthorName;
            }
        }
        catch (HttpRequestException)
        {
            // URL parsing remains useful when metadata is temporarily unavailable.
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            // Metadata retrieval has a short timeout and must not block reference creation.
        }

        return new VideoSourceMetadata(
            VideoSourceType.YouTube,
            sourceUrl.ToString(),
            "YouTube",
            videoId,
            title,
            thumbnailUrl,
            channelName,
            $"https://www.youtube.com/embed/{Uri.EscapeDataString(videoId)}");
    }

    private static string? GetVideoId(Uri sourceUrl)
    {
        string? id = null;
        if (sourceUrl.Host.EndsWith("youtu.be", StringComparison.OrdinalIgnoreCase))
        {
            id = sourceUrl.AbsolutePath.Trim('/').Split('/', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
        }
        else
        {
            var pathParts = sourceUrl.AbsolutePath.Trim('/').Split('/', StringSplitOptions.RemoveEmptyEntries);
            if (pathParts.FirstOrDefault() is "shorts" or "embed" or "live")
                id = pathParts.Skip(1).FirstOrDefault();
            else
            {
                var query = QueryHelpers.ParseQuery(sourceUrl.Query);
                id = query.TryGetValue("v", out var value) ? value.FirstOrDefault() : null;
            }
        }

        return !string.IsNullOrWhiteSpace(id) && id.Length == 11 && id.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_')
            ? id
            : null;
    }

    private sealed class YouTubeOEmbedResponse
    {
        [JsonPropertyName("title")]
        public string? Title { get; init; }

        [JsonPropertyName("author_name")]
        public string? AuthorName { get; init; }

        [JsonPropertyName("thumbnail_url")]
        public string? ThumbnailUrl { get; init; }
    }
}
