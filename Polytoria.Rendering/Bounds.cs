using System.Numerics;

namespace Polytoria.Rendering;

public readonly struct Bounds
{
	public Vector3 Min { get; }
	public Vector3 Max { get; }

	public Vector3 Center => (Min + Max) / 2;
	public Vector3 Size => Max - Min;

	public Bounds(Vector3 min, Vector3 max)
	{
		Min = min;
		Max = max;
	}

	public static Bounds Empty => new(new Vector3(float.PositiveInfinity), new Vector3(float.NegativeInfinity));
	public bool IsEmpty => float.IsPositiveInfinity(Min.X) || float.IsNegativeInfinity(Max.X);
	
	public Bounds Encapsulate(Vector3 point)
	{
		if (IsEmpty)
		{
			return new Bounds(point, point);
		}

		return new Bounds(Vector3.Min(Min, point), Vector3.Max(Max, point));
	}

	public Bounds Encapsulate(Bounds other)
	{
		if (other.IsEmpty) return this;
		if (IsEmpty) return other;

		return new Bounds(
			Vector3.Min(Min, other.Min),
			Vector3.Max(Max, other.Max)
		);
	}

	public Bounds Expand(float amount)
	{
		Vector3 v = new(amount);
		return new Bounds(Min - v, Max + v);
	}
}