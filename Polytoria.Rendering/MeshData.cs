namespace Polytoria.Rendering;

public sealed class MeshData
{
	public MeshData(IEnumerable<Vertex> vertices, IEnumerable<uint> indices)
	{
		Vertices = vertices.ToArray();
		Indices = indices.ToArray();
	}

	public Vertex[] Vertices { get; }
	public uint[] Indices { get; }
}