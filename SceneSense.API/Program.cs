using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.FileProviders;
using SceneSense.API.Middleware;
using SceneSense.Application.Interfaces.Repositories;
using SceneSense.Application.Interfaces.Services;
using SceneSense.Application.Services;
using SceneSense.Infrastructure.Data;
using SceneSense.Infrastructure.Repositories;
using SceneSense.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<SceneSenseDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repositories
builder.Services.AddScoped<IVideoRepository, VideoRepository>();
builder.Services.AddScoped<ISceneRepository, SceneRepository>();
builder.Services.AddScoped<ITranscriptSegmentRepository, TranscriptSegmentRepository>();

// Services
builder.Services.AddScoped<IVideoService, VideoService>();
builder.Services.AddScoped<ISceneService, SceneService>();
builder.Services.AddScoped<ISceneSearchService, SceneSearchService>();
builder.Services.AddScoped<IVideoClipService, VideoClipService>();
builder.Services.AddScoped<ISceneSummaryService, SceneSummaryService>();
builder.Services.AddScoped<IVideoSummaryService, VideoSummaryService>();
builder.Services.AddScoped<ITranscriptSegmentService, TranscriptSegmentService>();
builder.Services.AddScoped<IVideoProcessingService, VideoProcessingService>();
builder.Services.AddHttpClient("HuggingFace");
builder.Services.AddHttpClient("YouTubeMetadata", client => client.Timeout = TimeSpan.FromSeconds(10));
builder.Services.AddScoped<ISceneUnderstandingService, SceneUnderstandingService>();
builder.Services.AddScoped<IAiTextGenerationService, HuggingFaceTextGenerationService>();
builder.Services.AddScoped<IVideoSourceProvider, YouTubeVideoSourceProvider>();
builder.Services.AddScoped<IVideoSourceProvider, ExternalUrlVideoSourceProvider>();
builder.Services.AddScoped<IVideoSourceService, VideoSourceService>();
builder.Services.AddScoped<IVideoMediaResolver, VideoMediaResolver>();

var app = builder.Build();

var uploadsPath = Path.Combine(app.Environment.ContentRootPath, "Uploads");
Directory.CreateDirectory(uploadsPath);

var uploadContentTypes = new FileExtensionContentTypeProvider();
uploadContentTypes.Mappings[".mp4"] = "video/mp4";
uploadContentTypes.Mappings[".avi"] = "video/x-msvideo";
uploadContentTypes.Mappings[".mov"] = "video/quicktime";
uploadContentTypes.Mappings[".mkv"] = "video/x-matroska";

// Scene thumbnails have historically been generated in Uploads/Thumbnails while
// their stored paths use a lowercase /uploads/thumbnails URL.
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(Path.Combine(uploadsPath, "Thumbnails")),
    RequestPath = "/uploads/thumbnails"
});

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(uploadsPath),
    RequestPath = "/uploads",
    ContentTypeProvider = uploadContentTypes
});

app.UseSwagger();
app.UseSwaggerUI();

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseAuthorization();
app.MapControllers();

app.Run();
