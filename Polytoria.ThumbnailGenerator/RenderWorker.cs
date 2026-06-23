using System.Collections.Concurrent;
using System.Drawing;
using Polytoria.Rendering;
using Polytoria.Rendering.GL;
using Polytoria.ThumbnailGenerator.DTOs;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using Silk.NET.Windowing;

namespace Polytoria.ThumbnailGenerator;

public class RenderWorker : IHostedService, IDisposable
{
	private readonly BlockingCollection<RenderWorkItem> _queue = new();
	private readonly TaskCompletionSource _ready = new(TaskCreationOptions.RunContinuationsAsynchronously);

	private Thread? _thread;
	private IWindow? _window;
	private GLRenderer? _renderer;
	private volatile bool _stopping;
	private bool _disposed;


	public Task StartAsync(CancellationToken cancellationToken)
	{
		_thread = new Thread(RenderThreadMain)
		{
			Name = "RenderWorkerThread",
			IsBackground = true
		};
		_thread.Start();
		return _ready.Task.WaitAsync(cancellationToken);
	}

	public Task StopAsync(CancellationToken cancellationToken)
	{
		_stopping = true;
		_queue.CompleteAdding();

		if (_thread != null && _thread.IsAlive)
		{
			_thread.Join(TimeSpan.FromSeconds(5));
		}

		return Task.CompletedTask;
	}

	public Task<RenderResponse> RenderAsync(RenderRequest request, CancellationToken cancellationToken)
	{
		if (_disposed)
		{
			throw new ObjectDisposedException(nameof(RenderWorker));
		}

		TaskCompletionSource<RenderResponse> completionSource = new(TaskCreationOptions.RunContinuationsAsynchronously);
		RenderWorkItem item = new RenderWorkItem
		{
			Request = request,
			CompletionSource = completionSource,
			CancellationToken = cancellationToken
		};

		try
		{
			_queue.Add(item);
		}
		catch (OperationCanceledException)
		{
			completionSource.TrySetCanceled(cancellationToken);
		}
		catch (InvalidOperationException e)
		{
			completionSource.TrySetException(e);
		}

		return completionSource.Task;
	}

	private void RenderThreadMain()
	{
		WindowOptions options = WindowOptions.Default with
		{
			Size = new Vector2D<int>(1, 1),
			Title = "Polytoria Thumbnail Service",
			IsVisible = false,
			VSync = false,
			UpdatesPerSecond = 60,
			FramesPerSecond = 1
		};

		_window = Window.Create(options);
		_window.Load += () =>
		{
			_renderer = new GLRenderer(_window.CreateOpenGL());
			_renderer.Resize(1, 1);
			_ready.TrySetResult();
		};

		_window.Update += (dt) =>
		{
			ProcessPendingJobs();

			if (_stopping)
			{
				_window.Close();
			}
		};

		_window.Closing += () =>
		{
			_renderer?.Dispose();
			_renderer = null;
		};

		try
		{
			_window.Run();
		}
		catch (Exception ex)
		{
			_ready.TrySetException(ex);
			FailAllPending(ex);
		}
	}

	private void ProcessPendingJobs()
	{
		if (_renderer == null)
		{
			return;
		}

		while (_queue.TryTake(out RenderWorkItem item))
		{
			if (item.CancellationToken.IsCancellationRequested)
			{
				item.CompletionSource.TrySetCanceled(item.CancellationToken);
				continue;
			}

			try
			{
				RenderScene scene = ToScene(item.Request);
				byte[] png = _renderer.RenderPng(scene);

				item.CompletionSource.TrySetResult(new RenderResponse
				{
					Success = true,
					Message = "Render success",
					ImageBase64 = Convert.ToBase64String(png)
				});
			}
			catch (Exception ex)
			{
				item.CompletionSource.TrySetResult(new RenderResponse
				{
					Success = false,
					Message = ex.Message
				});
			}
		}
	}

	private void FailAllPending(Exception ex)
	{
		while (_queue.TryTake(out RenderWorkItem item))
		{
			item.CompletionSource.TrySetException(ex);
		}
	}

	public void Dispose()
	{
		if (_disposed) return;

		_stopping = true;
		_queue.Dispose();
		_disposed = true;
	}

	private static RenderScene ToScene(RenderRequest request)
	{
		if (request.Type is not ("avatar" or "asset"))
		{
			throw new InvalidOperationException("Unsupported render type: " + request.Type);
		}

		if (request.ModelPaths.Length == 0)
		{
			throw new InvalidOperationException("No model paths provided");
		}

		int width = Math.Clamp(request.Width, 32, 4096);
		int height = Math.Clamp(request.Height, 32, 4096);

		return new RenderScene
		{
			ModelPaths = request.ModelPaths,
			Width = width,
			Height = height,
			ClearColor = request.Transparent ? Color.Transparent : Color.Black,
			CameraX = request.CameraX,
			CameraY = request.CameraY,
			CameraPadding = request.CameraPadding,
			CameraFov = request.CameraFov
		};
	}

	private struct RenderWorkItem
	{
		public RenderRequest Request;
		public TaskCompletionSource<RenderResponse> CompletionSource;
		public CancellationToken CancellationToken;
	}
}