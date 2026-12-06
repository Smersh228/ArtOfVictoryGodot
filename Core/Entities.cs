using System.Collections;

namespace Core;

public enum RuleSets
{
	Berlin,
}

public record struct Players(Army[] Army)
{
	public readonly byte Count => (byte)Army.Length;
};

///<summary>[(ushort Index, ushort ExecutorId)] => ushort OrderId</summary>
public sealed class Turns : Dictionary<(ushort Index, ushort ExecutorId), ushort>;

public record struct Order<TEvents>(TEvents[] Events) where TEvents : Enum;

public abstract record SquadSet(Army[] Army);

public abstract class Squads(ushort size)
{
	public ushort[] Key { get; init; } = new ushort[size];
	public Pos[] Positions { get; init; } = new Pos[size];
}

public record EventParamValues(
	Dictionary<(ushort OrderId, ushort Index), byte> Byte,
	Dictionary<(ushort OrderId, ushort Index), short> Short,
	Dictionary<(ushort OrderId, ushort Index), BitArray> BitSet);

public record ExecutionParamValues(
	Dictionary<(ushort TurnIndex, ushort ExecutorId, ushort Index), byte> Byte,
	Dictionary<(ushort TurnIndex, ushort ExecutorId, ushort Index), short> Short,
	Dictionary<(ushort TurnIndex, ushort ExecutorId, ushort Index), ushort> UShort,
	Dictionary<(ushort TurnIndex, ushort ExecutorId, ushort Index), BitArray> BitSet);

///<summary>Array accepts squad KEY. BitArray stores bool for order key</summary>
public record struct SquadOrders(BitArray[] IndexBits);

public abstract class Map(ushort size)
{
	public Dictionary<Pos, ushort> Key = new(size);

	private static readonly
	Dictionary<Pos, (Pos L, Pos R)> Sector60Vecs = new()
	{
		[Dir.Top] = (Dir.TopL, Dir.TopR),
		[Dir.TopR] = (Dir.Top, Dir.BotR),
		[Dir.BotR] = (Dir.TopR, Dir.Bot),
		[Dir.Bot] = (Dir.BotR, Dir.BotL),
		[Dir.BotL] = (Dir.Bot, Dir.TopL),
		[Dir.TopL] = (Dir.BotL, Dir.Top),
	};

	public static IEnumerable<Pos> Sector60(Pos from, Pos dir, byte range)
	{
		(Pos L, Pos R) = Sector60Vecs[dir];
		Pos pos0 = from + dir;

		for (byte l = 0; l < range; l++)
			for (byte r = 0; r < range; r++)
				yield return pos0 + (L * l) + (R * r);
	}

	public static bool IsInSector60(Pos target, Pos center, Pos secDir)
	{
		var dir = target.Vec2 - center.Vec2;
		short deg = (short)secDir.Vec2.AngleTo(dir);
		return MathF.Abs(deg) <= 30;
	}
}
