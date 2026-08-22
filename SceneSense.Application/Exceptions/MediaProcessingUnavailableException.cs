namespace SceneSense.Application.Exceptions;

public sealed class MediaProcessingUnavailableException : Exception
{
    public MediaProcessingUnavailableException(string sourceType)
        : base("This source is stored as an external video reference. Scene extraction, transcription, and clip generation require an accessible media source.")
    {
        SourceType = sourceType;
    }

    public string SourceType { get; }
}
