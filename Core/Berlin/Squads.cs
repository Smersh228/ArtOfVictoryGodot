using System.Collections;

namespace Core.Berlin;

public enum Type : byte
{
	Trooper,
	Artillery,
	GroundVehicle,
	GroundVehiclceDefensive,
	TankLight,
	TankMedium,
	TankHeavy,
	AviationLight,
	AviationHeavy,
	Building,
}

public record struct Durability(byte Rolls, byte Value, byte Loss);

public readonly record struct FirePower(byte[] Accuracy, Dictionary<Type, byte[]> Normal, Dictionary<Type, byte[]> Melee)
{
	public byte Range => (byte)Accuracy.Length;

	public Span<byte> this[Type type]
	{
		get
		{
			if (Melee.ContainsKey(type))
				return Melee[type];
			else if (Normal.ContainsKey(type))
				return Normal[type];
			else return [];
		}
	}

	public FirePower() : this([], [], []) { }
}

public record SquadSet(Army[] Army, Type[] Type, byte[] BaseArmor, byte[] Cost, Durability[] Durability, byte[] BaseCount, byte[] MaxAmmo, FirePower[] FirePower) : Core.SquadSet(Army);

public class Squads(ushort size) : Core.Squads(size)
{
	public readonly byte[] Loss = new byte[size];
	public readonly byte[] ArmorChange = new byte[size];
	public readonly byte[] AmmoLoss = new byte[size];
	public readonly Pos[] Direction = new Pos[size];
	public readonly BitArray FireSupression = new(size);
	public readonly BitArray IsStopped = new(size);
}

public readonly ref struct Squad(ushort Id, Session DB)
{
	public ushort ID => Id;
	public ushort Key => DB.Squads.Key[ID];
	// Record
	public Army Army => DB.SquadSet.Army[Key];
	public Type Type => DB.SquadSet.Type[Key];
	public byte BaseArmor => DB.SquadSet.BaseArmor[Key];
	public byte Cost => DB.SquadSet.Cost[Key];
	public Durability Durability => DB.SquadSet.Durability[Key];
	public byte BaseCount => DB.SquadSet.BaseCount[Key];
	public byte MaxAmmo => DB.SquadSet.MaxAmmo[Key];
	public FirePower FirePower => DB.SquadSet.FirePower[Key];
	public BitArray OrderSet => DB.SquadOrders.IndexBits[Key];
	// Instance
	public ref Pos Pos => ref DB.Squads.Positions[ID];
	public ref Pos Direction => ref DB.Squads.Direction[ID];
	public ref byte AmmoLoss => ref DB.Squads.AmmoLoss[ID];
	public ref byte ArmorChange => ref DB.Squads.ArmorChange[ID];
	public ref byte Loss => ref DB.Squads.Loss[ID];
	public bool FireSupression
	{
		get => DB.Squads.FireSupression[ID];
		set => DB.Squads.FireSupression[ID] = value;
	}
	// Computes
	public byte Ammo => (byte)(MaxAmmo - AmmoLoss);
	public byte Armor => (byte)(BaseArmor - ArmorChange);
	public byte Count => (byte)(BaseCount - Loss);
	public byte DurabilityValue => (byte)(Durability.Value - Loss);
	// Functions
	public bool CanExecute(ushort orderId) => OrderSet[orderId];
	public bool Sector60(Pos pos) => Core.Map.IsInSector60(pos, Pos, Direction);
	public byte FP(Squad enemy)
	{
		var dist = Pos.Distance(enemy.Pos);
		if (dist > FirePower.Range) return 0;

		var power = FirePower[enemy.Type];
		if (power.Length == 0) return 0;

		byte level = (byte)(power.Length - Count);
		return power[level];
	}
}
