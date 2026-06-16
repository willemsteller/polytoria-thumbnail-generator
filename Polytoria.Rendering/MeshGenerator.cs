using System.Numerics;

namespace Polytoria.Rendering;

public static class MeshGenerator
{
	public static MeshData CreateCube()
	{
		List<Vertex> vertices =
		[
			new Vertex { Position = new Vector3(0.5f, -0.5f, -0.5f), Uv = new Vector2(0.0f, 0.0f), Normal = new Vector3(0, 0, -1) },
			new Vertex { Position = new Vector3(-0.5f, -0.5f, -0.5f), Uv = new Vector2(1.0f, 0.0f), Normal = new Vector3(0, 0, -1) },
			new Vertex { Position = new Vector3(-0.5f, 0.5f, -0.5f), Uv = new Vector2(1.0f, 1.0f), Normal = new Vector3(0, 0, -1) },
			new Vertex { Position = new Vector3(0.5f, 0.5f, -0.5f), Uv = new Vector2(0.0f, 1.0f), Normal = new Vector3(0, 0, -1) },
			new Vertex { Position = new Vector3(-0.5f, -0.5f, 0.5f), Uv = new Vector2(0.0f, 0.0f), Normal = new Vector3(0, 0, 1) },
			new Vertex { Position = new Vector3(0.5f, -0.5f, 0.5f), Uv = new Vector2(1.0f, 0.0f), Normal = new Vector3(0, 0, 1) },
			new Vertex { Position = new Vector3(0.5f, 0.5f, 0.5f), Uv = new Vector2(1.0f, 1.0f), Normal = new Vector3(0, 0, 1) },
			new Vertex { Position = new Vector3(-0.5f, 0.5f, 0.5f), Uv = new Vector2(0.0f, 1.0f), Normal = new Vector3(0, 0, 1) },
			new Vertex { Position = new Vector3(-0.5f, -0.5f, -0.5f), Uv = new Vector2(0.0f, 0.0f), Normal = new Vector3(-1, 0, 0) },
			new Vertex { Position = new Vector3(-0.5f, -0.5f, 0.5f), Uv = new Vector2(1.0f, 0.0f), Normal = new Vector3(-1, 0, 0) },
			new Vertex { Position = new Vector3(-0.5f, 0.5f, 0.5f), Uv = new Vector2(1.0f, 1.0f), Normal = new Vector3(-1, 0, 0) },
			new Vertex { Position = new Vector3(-0.5f, 0.5f, -0.5f), Uv = new Vector2(0.0f, 1.0f), Normal = new Vector3(-1, 0, 0) },
			new Vertex { Position = new Vector3(0.5f, -0.5f, 0.5f), Uv = new Vector2(0.0f, 0.0f), Normal = new Vector3(1, 0, 0) },
			new Vertex { Position = new Vector3(0.5f, -0.5f, -0.5f), Uv = new Vector2(1.0f, 0.0f), Normal = new Vector3(1, 0, 0) },
			new Vertex { Position = new Vector3(0.5f, 0.5f, -0.5f), Uv = new Vector2(1.0f, 1.0f), Normal = new Vector3(1, 0, 0) },
			new Vertex { Position = new Vector3(0.5f, 0.5f, 0.5f), Uv = new Vector2(0.0f, 1.0f), Normal = new Vector3(1, 0, 0) },
			new Vertex { Position = new Vector3(-0.5f, -0.5f, -0.5f), Uv = new Vector2(0.0f, 0.0f), Normal = new Vector3(0, -1, 0) },
			new Vertex { Position = new Vector3(0.5f, -0.5f, -0.5f), Uv = new Vector2(1.0f, 0.0f), Normal = new Vector3(0, -1, 0) },
			new Vertex { Position = new Vector3(0.5f, -0.5f, 0.5f), Uv = new Vector2(1.0f, 1.0f), Normal = new Vector3(0, -1, 0) },
			new Vertex { Position = new Vector3(-0.5f, -0.5f, 0.5f), Uv = new Vector2(0.0f, 1.0f), Normal = new Vector3(0, -1, 0) },
			new Vertex { Position = new Vector3(-0.5f, 0.5f, 0.5f), Uv = new Vector2(0.0f, 0.0f), Normal = new Vector3(0, 1, 0) },
			new Vertex { Position = new Vector3(0.5f, 0.5f, 0.5f), Uv = new Vector2(1.0f, 0.0f), Normal = new Vector3(0, 1, 0) },
			new Vertex { Position = new Vector3(0.5f, 0.5f, -0.5f), Uv = new Vector2(1.0f, 1.0f), Normal = new Vector3(0, 1, 0) },
			new Vertex { Position = new Vector3(-0.5f, 0.5f, -0.5f), Uv = new Vector2(0.0f, 1.0f), Normal = new Vector3(0, 1, 0) }
		];

		List<uint> indices = [];
		for (uint i = 0; i < 6; i++)
		{
			uint offset = i * 4;
			indices.Add(offset + 0);
			indices.Add(offset + 1);
			indices.Add(offset + 2);
			indices.Add(offset + 2);
			indices.Add(offset + 3);
			indices.Add(offset + 0);
		}

		return new MeshData(vertices, indices);
	}
}
