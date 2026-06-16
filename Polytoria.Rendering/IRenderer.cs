namespace Polytoria.Rendering;

public interface IRenderer : IDisposable
{
	void Resize(int width, int height);
	void Render();
}