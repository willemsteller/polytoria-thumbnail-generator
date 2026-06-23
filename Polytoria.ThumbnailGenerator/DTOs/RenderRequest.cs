namespace Polytoria.ThumbnailGenerator.DTOs;

public class RenderRequest
{
	public string Type { get; init; } = "asset";
	public string[] ModelPaths { get; init; } = Array.Empty<string>();
	public int Width { get; init; } = 512;
	public int Height { get; init; } = 512;
	public bool Transparent { get; init; } = true;
	public float CameraX { get; init; } = 35f;
	public float CameraY { get; init; } = 135f;
	public float CameraPadding { get; init; } = 0.5f;
	public float CameraFov { get; init; } = 50f;
}