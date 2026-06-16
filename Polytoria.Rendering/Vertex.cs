using System.Numerics;
using System.Runtime.InteropServices;

namespace Polytoria.Rendering;

[StructLayout(LayoutKind.Sequential)]
public struct Vertex
{
	public Vector3 Position;
	public Vector3 Normal;
	public Vector2 Uv;
}