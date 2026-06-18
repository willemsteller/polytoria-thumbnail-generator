namespace Polytoria.Rendering;

public sealed class MeshData
{
	public MeshData(IEnumerable<Vertex> vertices, IEnumerable<uint> indices) : this(vertices.ToArray(), indices.ToArray()) { }

	public MeshData(Vertex[] vertices, uint[] indices)
	{
		Vertices = vertices;
		Indices = indices;
	}

	public Vertex[] Vertices { get; }
	public uint[] Indices { get; }
}