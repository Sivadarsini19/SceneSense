using System.Diagnostics;
using System.Globalization;
using SceneSense.Application.Interfaces.Services;

namespace SceneSense.Infrastructure.Services;

public class VideoProcessingService : IVideoProcessingService
{
    public async Task<double?> GetVideoDurationAsync(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Video file not found: {filePath}");

        var psi = new ProcessStartInfo
        {
            FileName = "ffprobe",
            Arguments = $"-v error -show_entries format=duration -of default=noprint_wrappers=1:nokey=1 \"{filePath}\"",
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        using var process = new Process { StartInfo = psi };

        try
        {
            process.Start();
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(
                "FFprobe could not be started. Ensure FFmpeg is installed and ffprobe is available in PATH.", ex);
        }

        var output = await process.StandardOutput.ReadToEndAsync();
        var error = await process.StandardError.ReadToEndAsync();
        await process.WaitForExitAsync();

        if (process.ExitCode != 0)
            throw new InvalidOperationException($"FFprobe failed (exit {process.ExitCode}): {error.Trim()}");

        var raw = output.Trim();
        if (double.TryParse(raw, NumberStyles.Any, CultureInfo.InvariantCulture, out var duration))
            return duration;

        throw new InvalidOperationException($"FFprobe returned an unexpected value: '{raw}'");
    }

    public async Task<string> GenerateThumbnailAsync(string videoPath, Guid videoId, Guid sceneId, double timestamp)
    {
        if (!File.Exists(videoPath))
            throw new FileNotFoundException($"Video file not found: {videoPath}");

        var thumbnailDir = Path.Combine(
            Path.GetDirectoryName(videoPath)!,
            "Thumbnails",
            videoId.ToString());

        Directory.CreateDirectory(thumbnailDir);

        var outputPath = Path.Combine(thumbnailDir, $"{sceneId}.jpg");

        var ts = timestamp.ToString("F3", CultureInfo.InvariantCulture);

        await RunFfmpegAsync(
            $"-ss {ts} -i \"{videoPath}\" -frames:v 1 -q:v 2 \"{outputPath}\" -y",
            "thumbnail generation");

        return $"/uploads/thumbnails/{videoId}/{sceneId}.jpg";
    }

    public async Task GenerateClipAsync(string videoPath, string outputPath, double startTime, double endTime)
    {
        if (!File.Exists(videoPath))
            throw new FileNotFoundException($"Video file not found: {videoPath}");

        if (startTime < 0 || endTime <= startTime)
            throw new InvalidOperationException("Scene clip timestamps are invalid.");

        var duration = (endTime - startTime).ToString("F3", CultureInfo.InvariantCulture);
        var start = startTime.ToString("F3", CultureInfo.InvariantCulture);

        try
        {
            await RunFfmpegAsync(
                $"-ss {start} -i \"{videoPath}\" -t {duration} -map 0:v:0 -map 0:a? -c:v libx264 -c:a aac -movflags +faststart \"{outputPath}\" -y",
                "clip generation");
        }
        catch
        {
            if (File.Exists(outputPath))
                File.Delete(outputPath);

            throw;
        }
    }

    private static async Task RunFfmpegAsync(string arguments, string operation)
    {
        var psi = new ProcessStartInfo
        {
            FileName = "ffmpeg",
            Arguments = arguments,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        using var process = new Process { StartInfo = psi };

        try
        {
            process.Start();
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(
                "FFmpeg could not be started. Ensure FFmpeg is installed and available in PATH.", ex);
        }

        await process.StandardOutput.ReadToEndAsync();
        var error = await process.StandardError.ReadToEndAsync();
        await process.WaitForExitAsync();

        if (process.ExitCode != 0)
            throw new InvalidOperationException($"FFmpeg {operation} failed (exit {process.ExitCode}): {error.Trim()}");
    }
}
