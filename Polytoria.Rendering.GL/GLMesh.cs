using System.Runtime.InteropServices;
using Polytoria.Rendering;
using Silk.NET.OpenGL;
using GLApi = Silk.NET.OpenGL.GL;

namespace Polytoria.Rendering.GL;

public sealed class GLMesh : IDisposable
{
	private readonly GLApi _gl;
	private readonly uint _indexCount;
	private readonly uint _vao;
	private readonly uint _vbo;
	private readonly uint _ebo;
	private bool _disposed;

	public GLMesh(GLApi gl, MeshData meshData)
	{
		_gl = gl;
		_indexCount = (uint)meshData.Indices.Length;
		uint vertexSize = (uint)Marshal.SizeOf<Vertex>();

		_vao = _gl.GenVertexArray();
		_gl.BindVertexArray(_vao);

		_vbo = _gl.GenBuffer();
		_gl.BindBuffer(BufferTargetARB.ArrayBuffer, _vbo);
		_gl.BufferData(BufferTargetARB.ArrayBuffer, (nuint)(meshData.Vertices.Length * vertexSize), meshData.Vertices, BufferUsageARB.StaticDraw);

		_ebo = _gl.GenBuffer();
		_gl.BindBuffer(BufferTargetARB.ElementArrayBuffer, _ebo);
		_gl.BufferData(BufferTargetARB.ElementArrayBuffer, (nuint)(meshData.Indices.Length * sizeof(uint)), meshData.Indices, BufferUsageARB.StaticDraw);

		_gl.EnableVertexAttribArray(0);
		_gl.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, vertexSize, 0);

		_gl.EnableVertexAttribArray(1);
		_gl.VertexAttribPointer(1, 3, VertexAttribPointerType.Float, false, vertexSize, Marshal.OffsetOf<Vertex>(nameof(Vertex.Normal)));

		_gl.EnableVertexAttribArray(2);
		_gl.VertexAttribPointer(2, 2, VertexAttribPointerType.Float, false, vertexSize, Marshal.OffsetOf<Vertex>(nameof(Vertex.Uv)));

		_gl.BindVertexArray(0);
	}

	public unsafe void Draw()
	{
		_gl.BindVertexArray(_vao);
		_gl.DrawElements(GLEnum.Triangles, _indexCount, DrawElementsType.UnsignedInt, (void*)0);
		_gl.BindVertexArray(0);
	}

	public void Dispose()
	{
		if (_disposed)
		{
			return;
		}

		_gl.DeleteBuffer(_ebo);
		_gl.DeleteBuffer(_vbo);
		_gl.DeleteVertexArray(_vao);
		_disposed = true;
		GC.SuppressFinalize(this);
	}
}