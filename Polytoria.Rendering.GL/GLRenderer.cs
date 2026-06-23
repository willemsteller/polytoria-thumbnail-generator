using System.Numerics;
using Polytoria.Assets;
using Polytoria.Rendering;
using Polytoria.Rendering.GL;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using StbImageWriteSharp;
using Buffer = System.Buffer;
using GLApi = Silk.NET.OpenGL.GL;

public class GLRenderer : IRenderer
{
	private readonly GLApi _gl;
	private readonly GLShader _shader;

	private readonly List<GLModel> _activeModels = new();
	private readonly Dictionary<string, GLModel> _modelCache = new();
	private readonly GLRenderTarget _renderTarget;

	private RenderScene? _scene;

	private uint _viewportWidth, _viewportHeight;
	private bool _disposed;

	Matrix4X4<float> _model, _view, _projection;

	public RenderScene? Scene => _scene;

	public GLRenderer(GLApi gl)
	{
		_gl = gl;
		Init();

		string assetRoot = Path.Combine(AppContext.BaseDirectory, "Assets");
		_shader = new GLShader(_gl, Path.Combine(assetRoot, "Shaders", "lit.vert"), Path.Combine(assetRoot, "Shaders", "lit.frag"));
		_renderTarget = new(gl);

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
		Vector4 clear = _scene != null ? new Vector4(_scene.ClearColor.R / 255f, _scene.ClearColor.G / 255f, _scene.ClearColor.B / 255f, _scene.ClearColor.A / 255f) : new Vector4(0.5f, 0.5f, 0.5f, 1.0f);
		_gl.ClearColor(clear.X, clear.Y, clear.Z, clear.W);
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

		foreach (var model in _activeModels)
		{
			model.Draw(_shader, _model);
		}
	}

	public byte[] RenderPng(RenderScene scene)
	{
		ObjectDisposedException.ThrowIf(_disposed, this);
		SetScene(scene);
		_renderTarget.Resize(scene.Width, scene.Height);
		_renderTarget.Bind();

		try
		{
			Resize(scene.Width, scene.Height);
			FitCamera(scene);
			Render();
			return ReadFramebufferPng(scene.Width, scene.Height);
		}
		finally
		{
			_renderTarget.Unbind();
		}
	}

	private unsafe byte[] ReadFramebufferPng(int width, int height)
	{
		byte[] pixels = new byte[width * height * 4];
		_gl.PixelStore(PixelStoreParameter.PackAlignment, 1);

		fixed (byte* ptr = pixels)
		{
			_gl.ReadPixels(0, 0, (uint)width, (uint)height, PixelFormat.Rgba, PixelType.UnsignedByte, ptr);
		}

		int stride = width * 4;
		byte[] temp = new byte[stride];

		for (int y = 0; y < height / 2; y++)
		{
			int top = y * stride;
			int bottom = (height - 1 - y) * stride;

			Buffer.BlockCopy(pixels, top, temp, 0, stride);
			Buffer.BlockCopy(pixels, bottom, pixels, top, stride);
			Buffer.BlockCopy(temp, 0, pixels, bottom, stride);
		}

		using MemoryStream stream = new();
		ImageWriter writer = new();
		writer.WritePng(pixels, width, height, ColorComponents.RedGreenBlueAlpha, stream);
		return stream.ToArray();
	}

	public void SetScene(RenderScene scene)
	{
		ObjectDisposedException.ThrowIf(_disposed, this);
		_scene = scene;
		_activeModels.Clear();

		foreach (string path in scene.ModelPaths)
		{
			_activeModels.Add(GetOrCreateModel(path));
		}
	}

	private GLModel GetOrCreateModel(string path)
	{
		string baseDir = AppContext.BaseDirectory;
		string fullPath = Path.GetFullPath(Path.Combine(baseDir, path));

		string allowedRoot = Path.GetFullPath(Path.Combine(baseDir, "Assets"));
		if (!fullPath.StartsWith(allowedRoot, StringComparison.OrdinalIgnoreCase))
		{
			throw new InvalidOperationException("Model path must be inside the Assets directory.");
		}

		if (!File.Exists(fullPath))
		{
			throw new FileNotFoundException("Model file was not found.", fullPath);
		}

		if (_modelCache.TryGetValue(fullPath, out GLModel? cached))
		{
			return cached;
		}

		ModelData data = GltfModelLoader.Load(fullPath);
		GLModel model = new(_gl, data);
		_modelCache[fullPath] = model;
		return model;
	}

	private void FitCamera(RenderScene scene)
	{
		Bounds bounds = Bounds.Empty;

		foreach (GLModel model in _activeModels)
		{
			bounds = bounds.Encapsulate(model.Bounds);
		}

		if (bounds.IsEmpty)
		{
			throw new InvalidOperationException("Cannot fit camera because the scene has no geometry");
		}

		bounds = bounds.Expand(MathF.Max(0f, scene.CameraPadding));

		Vector3 center = bounds.Center;
		Vector3 size = bounds.Size;

		float aspect = scene.Width / (float)scene.Height;
		float fov = Math.Clamp(DegToRad(scene.CameraFov), DegToRad(5f), DegToRad(120f));

		float fitHeight = MathF.Max(size.Y, size.X / MathF.Max(aspect, 0.0001f));
		float fitDepth = size.Z * 0.5f;

		float dist = (fitHeight * 0.5f) / MathF.Tan(fov * 0.5f);
		dist += fitDepth;
		dist = MathF.Max(dist, 1f);

		float pitch = DegToRad(scene.CameraX);
		float yaw = DegToRad(scene.CameraY);

		Vector3 dirFromCenter = Vector3.Normalize(new Vector3(
			MathF.Cos(pitch) * MathF.Sin(yaw),
			MathF.Sin(pitch),
			MathF.Cos(pitch) * MathF.Cos(yaw)
		));

		Vector3 eye = center + dirFromCenter * dist;
		_view = Matrix4X4.CreateLookAt(
			ToVector3D(eye),
			ToVector3D(center),
			ToVector3D(Vector3.UnitY)
		);

		_projection = Matrix4X4.CreatePerspectiveFieldOfView(
			fov,
			aspect,
			0.1f,
			1000f
		);
	}

	public void FitActiveScene()
	{
		if (_scene != null) FitCamera(_scene);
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
	}

	public void Dispose()
	{
		if (_disposed)
		{
			return;
		}
		_shader.Dispose();
		_renderTarget.Dispose();
		foreach (var model in _modelCache.Values.Distinct())
		{
			model.Dispose();
		}
		_activeModels.Clear();
		_modelCache.Clear();

		_disposed = true;
		GC.SuppressFinalize(this);
	}

	private static Vector3D<float> ToVector3D(Vector3 value)
	{
		return new Vector3D<float>(value.X, value.Y, value.Z);
	}

	private static float DegToRad(float deg)
	{
		return deg * MathF.PI / 180f;
	}
}