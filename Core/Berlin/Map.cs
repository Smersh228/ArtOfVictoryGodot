namespace Core.Berlin;

[Flags]
public enum Flags : byte
{
	None = 0,
	Barrier = 1,
	TroopTrench = 2,
	TankTrench = 4,
	DOT = 8,
	Smoke = 16,
}

public record struct Tiles(Flags[] FlagBits);

public class Map(ushort size) : Core.Map(size)
{
	public Dictionary<Pos, bool> isSmoked = new(size);
}

public readonly ref struct Tile(Pos pos, Session DB)
{
	public Pos Pos => pos;
	public ushort Key => DB.Map.Key[Pos];
	// Record
	public Flags Flags => DB.TileSet.FlagBits[Key];
	// Instance
	public bool IsSmoked => DB.Map.isSmoked[Pos];
}
