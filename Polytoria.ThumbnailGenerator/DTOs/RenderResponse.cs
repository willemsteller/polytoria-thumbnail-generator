namespace Polytoria.ThumbnailGenerator.DTOs;

public class RenderResponse
{
	public bool Success { get; init; } = false;
	public string Message { get; init; } = null!;
	public string? ImageBase64 { get; init; } = null;
}