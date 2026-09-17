using System.Numerics;

namespace Core;

enum Axis
{
	///<summary> Top -> Bottom </summary>
	L1,
	///<summary> Bottom right -> Top left </summary>
	L2,
	///<summary> Bottom left -> Top Right </summary>
	L3
}

///<summary> Axial coordinates directions (all 6 values)</summary>
public static class Dir
{
	public static readonly Pos
	Top = new(00, -1),
	TopR = new(+1, -1),
	BotR = new(+1, 00),
	Bot = new(00, +1),
	BotL = new(-1, +1),
	TopL = new(-1, 00);
}

public record struct Pos(sbyte L1, sbyte L2) : IEquatable<Pos>
{
	static public Pos operator +(Pos a, Pos b) => new((sbyte)(a.L1 + b.L1), (sbyte)(a.L2 + b.L2));

	static public Pos operator *(Pos a, byte b) => new((sbyte)(a.L1 * b), (sbyte)(a.L2 * b));

	public readonly Vector2 Vec2
	{
		get
		{
			float x = HStep * L1;
			float vOffset = -((L1 / 2f) + L2);
			float y = VStep * vOffset;
			return new(x, y);
		}
	}

	// For 2D transformation
	const float
	Root3 = 1.732051f,
	HStep = Root3 / 2f,
	VStep = 1f;
};

public static class Vector2Extension
{
	/// <summary>
	/// Returns angle in <b>degrees</b>
	/// </summary>
	public static float AngleTo(this Vector2 a, Vector2 b)
	{
		float dot = Vector2.Dot(a, b);
		float cosAlpha = dot / (a.Length() * b.Length());
		float rad = MathF.Acos(cosAlpha);
		return rad * 180f / MathF.PI;
	}
}
