namespace Core;

public static class RadialMap
{
	///<summary> radius: [1 ; 127] </summary>
	public static IEnumerable<Pos> Positions(byte radius)
	{
		const byte
		MinRadius = 1,
		MaxRadius = 127;
		radius = byte.Clamp(radius, MinRadius, MaxRadius);

		sbyte L1, L2;

		for (L1 = (sbyte)-radius; L1 < 1; L1++)
		{
			for (L2 = (sbyte)(-radius - L1); L2 < radius + 1; L2++)
			{
				yield return new Pos(L1, L2);
			}
		}
		for (; L1 < radius + 1; L1++)
		{
			for (L2 = (sbyte)-radius; L2 <= radius - L1; L2++)
			{
				yield return new Pos(L1, L2);
			}
		}
	}

	public static int Area(int radius)
	{
		int res = radius * radius;
		for (int i = 1; i <= radius; i++)
			res -= i * 2;
		return res;
	}
}
