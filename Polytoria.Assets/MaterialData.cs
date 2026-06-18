using System.Numerics;

namespace Polytoria.Assets;

public class MaterialData
{
	public Vector4 BaseColorFactor { get; init; } = Vector4.One;
	public int? BaseColorTextureIndex { get; init; }
	public bool DoubleSided { get; init; }
	public bool AlphaBlend { get; init; }
	public float AlphaCutoff { get; init; } = 0.5f;
}