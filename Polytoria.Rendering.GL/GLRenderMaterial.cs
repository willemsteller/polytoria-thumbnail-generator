using System.Numerics;
using Silk.NET.OpenGL;

namespace Polytoria.Rendering.GL;

public class GLRenderMaterial
{
	public static GLRenderMaterial Default { get; } = new();

	public Vector4 BaseColor { get; init; } = Vector4.One;
	public GLTexture? AlbedoTexture { get; init; }
	public Vector3 SpecularColor { get; init; } = Vector3.One;
	public float Shininess { get; init; } = 32f;
	public bool DoubleSided { get; init; }
	public bool AlphaBlend { get; init; }
	public float AlphaCutoff { get; init; } = 0.5f;

	public void Apply(GLShader shader)
	{
		bool hasAlbedoTex = false;
		shader.SetVector4("material.baseColor", BaseColor);
		shader.SetVector3("material.specular", SpecularColor);
		shader.SetFloat("material.shininess", Shininess);
		shader.SetFloat("material.alphaCutoff", AlphaCutoff);

		if (AlbedoTexture is not null)
		{
			AlbedoTexture.Use(TextureUnit.Texture0);
			shader.SetInt("material.albedoMap", 0);
			hasAlbedoTex = true;
		}

		shader.SetInt("material.useAlbedoTexture", hasAlbedoTex ? 1 : 0);
	}
}
