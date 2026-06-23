using System.Numerics;
using Polytoria.Assets;
using SharpGLTF.Schema2;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using GLApi = Silk.NET.OpenGL.GL;

namespace Polytoria.Rendering.GL;

public sealed class GLModel : IDisposable
{
	private readonly GLApi _gl;
	private readonly GLTexture[] _textures;
	private readonly GLRenderMaterial[] _materials;
	private readonly Primitive[] _primitives;
	private bool _disposed;

	public Bounds Bounds { get; }

	public GLModel(GLApi gl, ModelData modelData)
	{
		_gl = gl;
		_textures = CreateTextures(modelData.Textures);
		_materials = CreateMaterials(modelData.Materials);
		_primitives = CreatePrimitives(modelData.Primitives);
		Bounds = CalculateBounds(modelData.Primitives);
	}

	public void Draw(GLShader shader, Matrix4X4<float> model)
	{
		foreach (Primitive primitive in _primitives)
		{
			GLRenderMaterial material = primitive.Material;
			ApplyRenderState(material);
			material.Apply(shader);
			shader.SetMatrix4("model", primitive.Transform * model);
			primitive.Mesh.Draw();
		}

		_gl.Enable(EnableCap.CullFace);
		_gl.Enable(EnableCap.Blend);
	}

	public void Dispose()
	{
		if (_disposed)
		{
			return;
		}

		foreach (Primitive primitive in _primitives)
		{
			primitive.Mesh.Dispose();
		}

		foreach (GLTexture texture in _textures)
		{
			texture.Dispose();
		}

		_disposed = true;
		GC.SuppressFinalize(this);
	}

	private GLTexture[] CreateTextures(TextureData[] textures)
	{
		GLTexture[] result = new GLTexture[textures.Length];

		for (int i = 0; i < textures.Length; i++)
		{
			result[i] = new GLTexture(_gl, textures[i].Data, new GLTexture.ImportSettings { UseSrgb = textures[i].Srgb });
		}

		return result;
	}

	private GLRenderMaterial[] CreateMaterials(MaterialData[] materials)
	{
		GLRenderMaterial[] result = new GLRenderMaterial[materials.Length];

		for (int i = 0; i < materials.Length; i++)
		{
			MaterialData material = materials[i];
			result[i] = new GLRenderMaterial
			{
				BaseColor = material.BaseColorFactor,
				AlbedoTexture = GetTexture(material.BaseColorTextureIndex),
				DoubleSided = material.DoubleSided,
				AlphaBlend = material.AlphaBlend,
				AlphaCutoff = material.AlphaCutoff
			};
		}

		return result;
	}

	private Primitive[] CreatePrimitives(MeshPrimitiveData[] primitives)
	{
		Primitive[] result = new Primitive[primitives.Length];

		for (int i = 0; i < primitives.Length; i++)
		{
			MeshPrimitiveData primitive = primitives[i];
			result[i] = new Primitive(new GLMesh(_gl, primitive.Mesh), GetMaterial(primitive.MaterialIndex), primitive.Transform.ToGeneric());
		}

		return result;
	}

	private GLTexture? GetTexture(int? index)
	{
		return index is >= 0 && index < _textures.Length ? _textures[index.Value] : null;
	}

	private GLRenderMaterial GetMaterial(int index)
	{
		return index >= 0 && index < _materials.Length ? _materials[index] : GLRenderMaterial.Default;
	}

	private void ApplyRenderState(GLRenderMaterial material)
	{
		if (material.DoubleSided)
		{
			_gl.Disable(EnableCap.CullFace);
		}
		else
		{
			_gl.Enable(EnableCap.CullFace);
		}

		if (material.AlphaBlend)
		{
			_gl.Enable(EnableCap.Blend);
		}
		else
		{
			_gl.Disable(EnableCap.Blend);
		}
	}

	private struct Primitive
	{
		public GLMesh Mesh { get; }
		public GLRenderMaterial Material { get; }
		public Matrix4X4<float> Transform { get; }

		public Primitive(GLMesh mesh, GLRenderMaterial material, Matrix4X4<float> transform)
		{
			Mesh = mesh;
			Material = material;
			Transform = transform;
		}
	}

	private static Bounds CalculateBounds(MeshPrimitiveData[] primitives)
	{
		Bounds bounds = Bounds.Empty;

		foreach (MeshPrimitiveData prim in primitives)
		{
			Matrix4x4 trans = prim.Transform;
			foreach (Vertex v in prim.Mesh.Vertices)
			{
				Vector3 p = Vector3.Transform(v.Position, trans);
				bounds = bounds.Encapsulate(p);
			}
		}

		return bounds;
	}
}
