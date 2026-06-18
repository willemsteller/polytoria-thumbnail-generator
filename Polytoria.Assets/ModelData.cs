using System.Numerics;

namespace Polytoria.Assets;

public class ModelData
{
	public required MeshPrimitiveData[] Primitives { get; init; }
	public required MaterialData[] Materials { get; init; }
	public required TextureData[] Textures { get; init; }
}