using Polytoria.Rendering;
using Polytoria.Rendering.GL;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using Silk.NET.Windowing;

namespace Polytoria.ThumbnailGenerator;

public class Program
{
    private static IWindow _window = null!;
    private static IRenderer _renderer = null!;

    public static void Main(string[] args)
    {
        WindowOptions options = WindowOptions.Default with
        {
            Size = new Vector2D<int>(800, 600),
            Title = "Polytoria Renderer",
        };

        _window = Window.Create(options);
        _window.Load += OnLoad;
        _window.Render += OnRender;
        _window.Closing += OnClosing;
        _window.FramebufferResize += OnFramebufferResize;
        _window.Run();
    }

    private static void OnLoad()
    {
        _renderer = new GLRenderer(_window.CreateOpenGL());
        UpdateFramebufferSize(_window.FramebufferSize);
    }

    private static void OnRender(double deltaTime)
    {
        _renderer.Render();
        _window.Title = $"Polytoria Renderer - FPS: {1.0 / deltaTime:F2}";
    }

    private static void OnClosing()
    {
        _renderer.Dispose();
    }

    private static void OnFramebufferResize(Vector2D<int> newSize)
    {
        UpdateFramebufferSize(newSize);
    }

    private static void UpdateFramebufferSize(Vector2D<int> framebufferSize)
    {
        if (framebufferSize.X <= 0 || framebufferSize.Y <= 0)
        {
            return;
        }

        _renderer.Resize(framebufferSize.X, framebufferSize.Y);
    }
}