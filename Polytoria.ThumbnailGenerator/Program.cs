using System.Text.Encodings.Web;
using System.Text.Json;
using Polytoria.Rendering;
using Polytoria.Rendering.GL;
using Polytoria.ThumbnailGenerator.DTOs;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using Silk.NET.Windowing;

namespace Polytoria.ThumbnailGenerator;

public class Program
{
	public static async Task Main(string[] args)
	{
		if (args.Contains("--preview"))
		{
			PreviewRunner.Run();
			return;
		}

		WebApplicationBuilder builder = WebApplication.CreateSlimBuilder(args);

		builder.Services.ConfigureHttpJsonOptions(options =>
		{
			options.SerializerOptions.Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping;
			options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
			options.SerializerOptions.TypeInfoResolverChain.Insert(0, AppJsonSerializerContext.Default);
		});

		builder.Services.AddSingleton<RenderWorker>();
		builder.Services.AddHostedService(sp => sp.GetRequiredService<RenderWorker>());

		WebApplication app = builder.Build();
		string? rendererKey = builder.Configuration["RENDERER_KEY"];

		app.MapGet("/health", () =>
		{
			return Results.Ok(new
			{
				ok = true
			});
		});

		app.MapPost("/render", async (RenderRequest req, RenderWorker worker, HttpContext ctx, CancellationToken cancellationToken) =>
		{
			if (!string.IsNullOrEmpty(rendererKey))
			{
				string? auth = ctx.Request.Headers.Authorization;
				if (!string.Equals(auth, rendererKey, StringComparison.Ordinal))
				{
					return Results.Json(
						new RenderResponse
						{
							Success = false,
							Message = "Forbidden"
						},
						AppJsonSerializerContext.Default.RenderResponse,
						statusCode: StatusCodes.Status403Forbidden
					);
				}
			}

			RenderResponse response = await worker.RenderAsync(req, cancellationToken);

			return Results.Json(
				response,
				statusCode: response.Success ? StatusCodes.Status200OK : StatusCodes.Status400BadRequest
			);
		});

		await app.RunAsync();
	}
}