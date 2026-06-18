namespace Polytoria.Assets;

public class TextureData
{
	public required byte[] Data { get; init; }
	public required string MimeType { get; init; }
	public bool Srgb { get; init; } = true;
}