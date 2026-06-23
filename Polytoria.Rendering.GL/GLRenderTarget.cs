using Silk.NET.OpenGL;
using GLApi = Silk.NET.OpenGL.GL;

namespace Polytoria.Rendering.GL;

public class GLRenderTarget : IDisposable
{
	private readonly GLApi _gl;

	private uint _framebuffer;
	private uint _colorTexture;
	private uint _depthRenderBuffer;
	private int _width;
	private int _height;
	private bool _disposed;

	public GLRenderTarget(GLApi gl)
	{
		_gl = gl;
	}

	public void Resize(int width, int height)
	{
		if (width <= 0) throw new ArgumentOutOfRangeException(nameof(width));
		if (height <= 0) throw new ArgumentOutOfRangeException(nameof(height));

		if (_framebuffer != 0 && _width == width && _height == height)
		{
			return;
		}

		DestroyHandles();

		_width = width;
		_height = height;

		_framebuffer = _gl.GenFramebuffer();
		_gl.BindFramebuffer(FramebufferTarget.Framebuffer, _framebuffer);

		_colorTexture = _gl.GenTexture();
		_gl.BindTexture(TextureTarget.Texture2D, _colorTexture);
		_gl.TexImage2D(TextureTarget.Texture2D, 0, InternalFormat.Rgba8, (uint)width, (uint)height, 0, PixelFormat.Rgba, PixelType.UnsignedByte, ReadOnlySpan<byte>.Empty);

		_gl.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Linear);
		_gl.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Linear);
		_gl.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapS, (int)TextureWrapMode.ClampToEdge);
		_gl.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapT, (int)TextureWrapMode.ClampToEdge);

		_gl.FramebufferTexture2D(FramebufferTarget.Framebuffer, FramebufferAttachment.ColorAttachment0, TextureTarget.Texture2D, _colorTexture, 0);

		_depthRenderBuffer = _gl.GenRenderbuffer();
		_gl.BindRenderbuffer(RenderbufferTarget.Renderbuffer, _depthRenderBuffer);
		_gl.RenderbufferStorage(RenderbufferTarget.Renderbuffer, InternalFormat.DepthComponent24, (uint)width, (uint)height);

		_gl.FramebufferRenderbuffer(FramebufferTarget.Framebuffer, FramebufferAttachment.DepthAttachment, RenderbufferTarget.Renderbuffer, _depthRenderBuffer);

		GLEnum status = _gl.CheckFramebufferStatus(FramebufferTarget.Framebuffer);
		if (status != GLEnum.FramebufferComplete)
		{
			throw new InvalidOperationException($"Framebuffer is incomplete: {status}");
		}

		_gl.BindFramebuffer(FramebufferTarget.Framebuffer, 0);
	}

	public void Bind()
	{
		_gl.BindFramebuffer(FramebufferTarget.Framebuffer, _framebuffer);
		_gl.Viewport(0, 0, (uint)_width, (uint)_height);
	}

	public void Unbind()
	{
		_gl.BindFramebuffer(FramebufferTarget.Framebuffer, 0);
	}

	private void DestroyHandles()
	{
		if (_depthRenderBuffer != 0)
		{
			_gl.DeleteRenderbuffer(_depthRenderBuffer);
			_depthRenderBuffer = 0;
		}

		if (_colorTexture != 0)
		{
			_gl.DeleteTexture(_colorTexture);
			_colorTexture = 0;
		}

		if (_framebuffer != 0)
		{
			_gl.DeleteFramebuffer(_framebuffer);
			_framebuffer = 0;
		}
	}

	public void Dispose()
	{
		if (_disposed) return;

		DestroyHandles();

		_disposed = true;
		GC.SuppressFinalize(this);
	}
}