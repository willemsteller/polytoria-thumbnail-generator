using Silk.NET.OpenGL;
using StbImageSharp;
using GLApi = Silk.NET.OpenGL.GL;

namespace Polytoria.Rendering.GL;

public sealed class GLTexture : IDisposable
{
	private readonly GLApi _gl;
	private bool _disposed;

	public unsafe GLTexture(GLApi gl, string path, ImportSettings settings = default)
	{
		_gl = gl;
		StbImage.stbi_set_flip_vertically_on_load(1);

		using Stream stream = File.OpenRead(path);
		ImageResult image = ImageResult.FromStream(stream, ColorComponents.RedGreenBlueAlpha);
		Width = image.Width;
		Height = image.Height;
		Handle = _gl.GenTexture();

		InternalFormat internalFormat = settings.UseSrgb ? InternalFormat.SrgbAlpha : InternalFormat.Rgba;

		Use();

		fixed (byte* pixelData = image.Data)
		{
			_gl.TexImage2D(TextureTarget.Texture2D, 0, internalFormat, (uint)Width, (uint)Height, 0, PixelFormat.Rgba, PixelType.UnsignedByte, pixelData);
		}

		_gl.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)settings.TextureMinFilter);
		_gl.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)settings.TextureMagFilter);
		_gl.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapS, (int)settings.TextureWrapMode);
		_gl.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapT, (int)settings.TextureWrapMode);
		_gl.GenerateMipmap(TextureTarget.Texture2D);
	}

	public unsafe GLTexture(GLApi gl, ReadOnlySpan<byte> data, ImportSettings settings = default)
	{
		_gl = gl;

		ImageResult image = ImageResult.FromMemory(data.ToArray(), ColorComponents.RedGreenBlueAlpha);
		Width = image.Width;
		Height = image.Height;
		Handle = _gl.GenTexture();

		InternalFormat internalFormat = settings.UseSrgb ? InternalFormat.SrgbAlpha : InternalFormat.Rgba;

		Use();

		fixed (byte* pixelData = image.Data)
		{
			_gl.TexImage2D(TextureTarget.Texture2D, 0, internalFormat, (uint)Width, (uint)Height, 0, PixelFormat.Rgba, PixelType.UnsignedByte, pixelData);
		}

		_gl.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)settings.TextureMinFilter);
		_gl.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)settings.TextureMagFilter);
		_gl.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapS, (int)settings.TextureWrapMode);
		_gl.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapT, (int)settings.TextureWrapMode);
		_gl.GenerateMipmap(TextureTarget.Texture2D);
	}

	public uint Handle { get; }
	public int Width { get; }
	public int Height { get; }

	public void Use(TextureUnit unit = TextureUnit.Texture0)
	{
		_gl.ActiveTexture(unit);
		_gl.BindTexture(TextureTarget.Texture2D, Handle);
	}

	public void Dispose()
	{
		if (_disposed)
		{
			return;
		}

		_gl.DeleteTexture(Handle);
		_disposed = true;
		GC.SuppressFinalize(this);
	}

	public struct ImportSettings
	{
		public TextureWrapMode TextureWrapMode = TextureWrapMode.Repeat;
		public TextureMinFilter TextureMinFilter = TextureMinFilter.Linear;
		public TextureMagFilter TextureMagFilter = TextureMagFilter.Linear;
		public bool UseSrgb = true;

		public ImportSettings()
		{
		}
	}
}