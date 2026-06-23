using System.Text.Json.Serialization;

namespace Polytoria.ThumbnailGenerator.DTOs;

[JsonSerializable(typeof(RenderRequest))]
[JsonSerializable(typeof(RenderResponse))]
internal sealed partial class AppJsonSerializerContext : JsonSerializerContext;