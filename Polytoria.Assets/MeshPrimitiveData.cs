using System.Numerics;
using Polytoria.Rendering;

namespace Polytoria.Assets;

public class MeshPrimitiveData
{
	public required MeshData Mesh { get; init; }
	public int MaterialIndex { get; init; }
	public Matrix4x4 Transform { get; init; } = Matrix4x4.Identity;
}