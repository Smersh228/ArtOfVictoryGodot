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

	public readonly byte Distance(Pos to)
	{
		int l1 = L1 - to.L1;
		int l2 = L2 - to.L2;
		int cubeSum = Math.Abs(l1) + Math.Abs(l1 + l2) + Math.Abs(l2);
		return (byte)(cubeSum / 2);
	}

	private static void Lerp(float a, float b, float t, out float result)
	{
		result = a + (b - a) * t;
	}

	private static void Round(ref float L1, ref float L2)
	{
		float
		L3 = -L1 + -L2,
		l1 = MathF.Round(L1),
		l2 = MathF.Round(L2),
		l3 = MathF.Round(L3),
		abs1 = MathF.Abs(l1 - L1),
		abs2 = MathF.Abs(l2 - L2),
		abs3 = MathF.Abs(l3 - L3);

		if (abs1 > abs2 && abs1 > abs3)
			l1 = -l2 + -l3;
		else if (abs2 > abs3)
			l2 = -l1 + -l3;

		L1 = l1;
		L2 = l2;
	}

	/// <summary>
	/// Includes FROM position
	/// </summary>
	public readonly IEnumerable<Pos> Raycast(Pos to)
	{
		var distance = Distance(to);
		var samples = distance + 1;

		for (byte s = 0; s < samples; s++)
		{
			float t = 1f / distance * s;
			Lerp(this.L1, to.L1, t, out float L1);
			Lerp(this.L2, to.L2, t, out float L2);
			Round(ref L1, ref L2);

			yield return new Pos((sbyte)L1, (sbyte)L2);
		}
	}

	public readonly bool IsNeighbour(Pos pos2)
	{
		short
		dif1 = (short)(L1 - pos2.L1),
		dif2 = (short)(L2 - pos2.L2);
		if (Math.Abs(dif1) + Math.Abs(dif2) < 2) return true;

		if (dif1 + dif2 == 0) return true;

		return false;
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
