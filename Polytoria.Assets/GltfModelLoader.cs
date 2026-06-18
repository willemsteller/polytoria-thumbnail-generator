using System.Numerics;
using Polytoria.Rendering;
using SharpGLTF.Schema2;

namespace Polytoria.Assets;

public static class GltfModelLoader
{
	public static ModelData Load(string path)
	{
		ModelRoot root = ModelRoot.Load(path);
		Scene scene = root.DefaultScene ?? root.LogicalScenes.FirstOrDefault() ?? throw new InvalidDataException("glTF has no scene");

		List<MeshPrimitiveData> primitives = new();
		List<MaterialData> materials = LoadMaterials(root);
		List<TextureData> textures = LoadTextures(root);

		foreach (Node rootNode in scene.VisualChildren)
		{
			TraverseNode(rootNode, Matrix4x4.Identity, primitives);
		}

		return new ModelData
		{
			Primitives = primitives.ToArray(),
			Materials = materials.ToArray(),
			Textures = textures.ToArray()
		};
	}

	private static void TraverseNode(Node node, Matrix4x4 parentTransform, List<MeshPrimitiveData> output)
	{
		Matrix4x4 world = node.LocalMatrix * parentTransform;

		if (node.Mesh != null)
		{
			foreach (var primitive in node.Mesh.Primitives)
			{
				output.Add(LoadPrimitive(primitive, world));
			}
		}

		foreach (Node child in node.VisualChildren)
		{
			TraverseNode(child, world, output);
		}
	}

	private static MeshPrimitiveData LoadPrimitive(MeshPrimitive prim, Matrix4x4 transform)
	{
		if (prim.DrawPrimitiveType != PrimitiveType.TRIANGLES)
		{
			throw new NotSupportedException("Only triangle primitives are currently supported");
		}

		var positions = prim.GetVertexAccessor("POSITION").AsVector3Array();
		var normals = prim.GetVertexAccessor("NORMAL")?.AsVector3Array();
		var uvs = prim.GetVertexAccessor("TEXCOORD_0")?.AsVector2Array();

		Vertex[] verts = new Vertex[positions.Count];

		for (int i = 0; i < verts.Length; i++)
		{
			verts[i] = new Vertex
			{
				Position = positions[i],
				Normal = normals != null ? normals[i] : Vector3.UnitY,
				Uv = uvs != null ? uvs[i] : Vector2.Zero
			};
		}

		uint[] indices;

		if (prim.IndexAccessor != null)
		{
			indices = prim.IndexAccessor.AsIndicesArray().ToArray();
		}
		else
		{
			indices = new uint[verts.Length];
			for (uint i = 0; i < verts.Length; i++)
			{
				indices[i] = i;
			}
		}

		return new MeshPrimitiveData
		{
			Mesh = new MeshData(verts, indices),
			MaterialIndex = prim.Material?.LogicalIndex ?? -1,
			Transform = transform
		};
	}

	private static List<MaterialData> LoadMaterials(ModelRoot root)
	{
		List<MaterialData> materials = new();

		foreach (var mat in root.LogicalMaterials)
		{
			Vector4 baseColorFactor = Vector4.One;
			int? baseColorTextureIndex = null;

			var baseColor = mat.FindChannel("BaseColor");

			if (baseColor.HasValue)
			{
				baseColorFactor = baseColor.Value.Color;
				if (baseColor.Value.Texture != null)
				{
					baseColorTextureIndex = baseColor.Value.Texture.LogicalIndex;
				}
			}

			materials.Add(new MaterialData
			{
				BaseColorFactor = baseColorFactor,
				BaseColorTextureIndex = baseColorTextureIndex,
				DoubleSided = mat.DoubleSided,
				AlphaBlend = mat.Alpha == AlphaMode.BLEND,
				AlphaCutoff = mat.AlphaCutoff
			});
		}

		return materials;
	}

	private static List<TextureData> LoadTextures(ModelRoot root)
	{
		List<TextureData> textures = new();

		foreach (var tex in root.LogicalTextures)
		{
			Image? image = tex.PrimaryImage;

			if (image == null)
			{
				throw new InvalidDataException($"Texture {tex.Name} has no image");
			}

			var content = image.Content;
			textures.Add(new TextureData
			{
				Data = content.Content.ToArray(),
				MimeType = content.MimeType ?? "application/octet-stream",
				Srgb = true
			});

		}
		return textures;
	}
}