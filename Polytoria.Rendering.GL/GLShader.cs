using System.Drawing;
using System.Numerics;
using System.Text;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using GLApi = Silk.NET.OpenGL.GL;

namespace Polytoria.Rendering.GL;

public sealed class GLShader : IDisposable
{
	private readonly Dictionary<string, int> _uniformLocations = new(StringComparer.Ordinal);
	private readonly GLApi _gl;
	private bool _disposed;

	public GLShader(GLApi gl, string vertexPath, string fragmentPath)
	{
		_gl = gl;

		string vertexSource = LoadSource(vertexPath);
		uint vertexShader = _gl.CreateShader(ShaderType.VertexShader);
		_gl.ShaderSource(vertexShader, vertexSource);
		CompileShader(vertexShader);

		string fragmentSource = LoadSource(fragmentPath);
		uint fragmentShader = _gl.CreateShader(ShaderType.FragmentShader);
		_gl.ShaderSource(fragmentShader, fragmentSource);
		CompileShader(fragmentShader);

		Handle = _gl.CreateProgram();
		_gl.AttachShader(Handle, vertexShader);
		_gl.AttachShader(Handle, fragmentShader);
		LinkProgram();

		_gl.DetachShader(Handle, vertexShader);
		_gl.DetachShader(Handle, fragmentShader);
		_gl.DeleteShader(vertexShader);
		_gl.DeleteShader(fragmentShader);
	}

	public uint Handle { get; }

	public void Use()
	{
		_gl.UseProgram(Handle);
	}

	public void SetInt(string name, int data)
	{
		Use();
		_gl.Uniform1(GetUniformLocation(name), data);
	}

	public void SetFloat(string name, float data)
	{
		Use();
		_gl.Uniform1(GetUniformLocation(name), data);
	}

	public void SetVector2(string name, Vector2 data)
	{
		Use();
		_gl.Uniform2(GetUniformLocation(name), data);
	}

	public void SetVector3(string name, Vector3 data)
	{
		Use();
		_gl.Uniform3(GetUniformLocation(name), data);
	}

	public void SetVector4(string name, Vector4 data)
	{
		Use();
		_gl.Uniform4(GetUniformLocation(name), data);
	}

	public void SetVector4(string name, Color data)
	{
		SetVector4(name, new Vector4(data.R / 255f, data.G / 255f, data.B / 255f, data.A / 255f));
	}

	public unsafe void SetMatrix4(string name, Matrix4X4<float> data)
	{
		Use();
		_gl.UniformMatrix4(GetUniformLocation(name), 1, false, (float*)&data);
	}

	public void Dispose()
	{
		if (_disposed)
		{
			return;
		}

		_gl.UseProgram(0);
		_gl.DeleteProgram(Handle);
		_uniformLocations.Clear();
		_disposed = true;
		GC.SuppressFinalize(this);
	}

	private static string LoadSource(string path)
	{
		using StreamReader reader = new(path, Encoding.UTF8);
		return reader.ReadToEnd();
	}

	private void CompileShader(uint shader)
	{
		_gl.CompileShader(shader);
		_gl.GetShader(shader, ShaderParameterName.CompileStatus, out int code);
		if (code != (int)GLEnum.True)
		{
			throw new InvalidOperationException($"Error while compiling shader {shader}:{Environment.NewLine}{_gl.GetShaderInfoLog(shader)}");
		}
	}

	private void LinkProgram()
	{
		_gl.LinkProgram(Handle);
		_gl.GetProgram(Handle, GLEnum.LinkStatus, out int code);
		if (code != (int)GLEnum.True)
		{
			throw new InvalidOperationException($"Error while linking program {Handle}:{Environment.NewLine}{_gl.GetProgramInfoLog(Handle)}");
		}
	}

	private int GetUniformLocation(string name)
	{
		if (_uniformLocations.TryGetValue(name, out int location))
		{
			return location;
		}

		location = _gl.GetUniformLocation(Handle, name);
		if (location >= 0)
		{
			_uniformLocations[name] = location;
			return location;
		}

		throw new KeyNotFoundException($"Shader uniform '{name}' was not found.");
	}
}