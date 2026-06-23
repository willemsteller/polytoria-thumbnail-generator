using System.Drawing;

namespace Polytoria.Rendering;

public class RenderScene
{
	public string[] ModelPaths { get; set; } = [];
	public int Width { get; set; } = 512;
	public int Height { get; set; } = 512;
	public Color ClearColor { get; init; } = Color.Transparent;
	public float CameraX { get; set; } = 20f;
	public float CameraY { get; set; } = 20f;
	public float CameraPadding { get; set; } = 0f;
	public float CameraFov { get; set; } = 50f;
}