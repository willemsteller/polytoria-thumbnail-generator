using System.Numerics;
using Polytoria.Assets;
using Polytoria.Rendering;
using Polytoria.Rendering.GL;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using GLApi = Silk.NET.OpenGL.GL;

public class GLRenderer : IRenderer
{
	private readonly GLApi _gl;
	private readonly GLShader _shader;

	private readonly List<GLModel> _models;

	private uint _viewportWidth, _viewportHeight;
	private bool _disposed;

	Matrix4X4<float> _model, _view, _projection;

	public GLRenderer(GLApi gl)
	{
		_gl = gl;
		Init();

		string assetRoot = Path.Combine(AppContext.BaseDirectory, "Assets");
		_shader = new GLShader(_gl, Path.Combine(assetRoot, "Shaders", "lit.vert"), Path.Combine(assetRoot, "Shaders", "lit.frag"));

		_models = new List<GLModel> {
			new GLModel(_gl, GltfModelLoader.Load(Path.Combine(assetRoot, "Models", "Pauly.glb"))),
			new GLModel(_gl, GltfModelLoader.Load(Path.Combine(assetRoot, "Models", "cobra.glb")))
		};

		Matrix4X4<float> scale = Matrix4X4.CreateScale(1f);
		Matrix4X4<float> rotation = Matrix4X4.CreateFromQuaternion(Quaternion<float>.Identity);
		Matrix4X4<float> translation = Matrix4X4.CreateTranslation(0f, 0f, 0f);
		_model = scale * rotation * translation;
		_projection = Matrix4X4.CreatePerspectiveFieldOfView(MathF.PI / 4f, 800f / 600f, 0.1f, 100f);
		_view = Matrix4X4.CreateLookAt(ToVector3D(new Vector3(8f, 10f, 18f)), ToVector3D(new Vector3(0f, 7f, 0f)), ToVector3D(new Vector3(0f, 1f, 0f)));

	}

	private void Init()
	{
		_gl.CullFace(GLEnum.Back);
		_gl.Enable(EnableCap.Blend);
		_gl.Enable(EnableCap.DepthTest);
		_gl.Enable(EnableCap.CullFace);
		_gl.Enable(EnableCap.Multisample);
		_gl.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);
	}

	public void Render()
	{
		ObjectDisposedException.ThrowIf(_disposed, this);

		_gl.ClearColor(0.5f, 0.5f, 0.5f, 1.0f);
		_gl.Clear((uint)(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit));
		_shader.Use();
		_shader.SetMatrix4("model", _model);
		_shader.SetMatrix4("view", _view);
		_shader.SetMatrix4("projection", _projection);

		_shader.SetVector3("ambientColor", new Vector3(0.6f, 0.6f, 0.6f));
		_shader.SetVector3("light.direction", new Vector3(-0.4f, -1.0f, -0.4f));
		_shader.SetVector3("light.diffuse", new Vector3(0.8f, 0.8f, 0.8f));
		_shader.SetVector3("light.specular", new Vector3(0f, 0f, 0f));
		_shader.SetVector3("viewPos", new Vector3(5f, 10f, 5f));

		foreach (var model in _models)
		{
			model.Draw(_shader, _model);
		}
	}

	public void Resize(int width, int height)
	{
		if (width <= 0 || height <= 0)
		{
			return;
		}

		_viewportWidth = (uint)width;
		_viewportHeight = (uint)height;
		_gl.Viewport(0, 0, _viewportWidth, _viewportHeight);
		_projection = Matrix4X4.CreatePerspectiveFieldOfView(MathF.PI / 4f, width / (float)height, 0.1f, 100f);
	}

	public void Dispose()
	{
		if (!_disposed)
		{
			_shader.Dispose();
			foreach (var model in _models)
			{
				model.Dispose();
			}
			_disposed = true;
			GC.SuppressFinalize(this);
		}
	}

	private static Vector3D<float> ToVector3D(Vector3 value)
	{
		return new Vector3D<float>(value.X, value.Y, value.Z);
	}
}