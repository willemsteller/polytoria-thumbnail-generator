using System.Drawing;
using Polytoria.Rendering;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using Silk.NET.Windowing;

namespace Polytoria.ThumbnailGenerator;

public static class PreviewRunner
{
	public static void Run()
	{
		IWindow? window = null;
		GLRenderer? renderer = null;

		RenderScene scene = new RenderScene
		{
			Width = 800,
			Height = 800,
			ModelPaths = [
				"Assets/Models/Pauly.glb",
				"Assets/Models/cobra.glb"
			],
			ClearColor = Color.Gray
		};

		WindowOptions options = WindowOptions.Default with
		{
			Size = new Vector2D<int>(scene.Width, scene.Height),
			Title = "Polytoria Renderer",
			IsVisible = true,
			VSync = true,
			UpdatesPerSecond = 60
		};

		window = Window.Create(options);

		window.Load += () =>
		{
			renderer = new GLRenderer(window.CreateOpenGL());
			renderer.SetScene(scene);
			renderer.Resize(window.FramebufferSize.X, window.FramebufferSize.Y);
		};

		float acc = 0f;

		window.Render += (dt) =>
		{
			acc += (float)dt;
			if (renderer == null) return;

			renderer.FitActiveScene();
			renderer.Render();
			window.Title = $"Polytoria Renderer = FPS: {1.0 / dt:F2}";
		};

		window.FramebufferResize += (size) =>
		{
			if (renderer == null) return;
			if (size.X <= 0 || size.Y <= 0) return;

			scene.Width = size.X;
			scene.Height = size.Y;

			renderer.SetScene(scene);
		};

		window.Closing += () =>
		{
			renderer?.Dispose();	
		};

		window.Run();
	}
}