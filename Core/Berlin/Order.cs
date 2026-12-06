using System.Collections;

namespace Core.Berlin;

public enum Events : byte
{
	ReqDistMin,
	ReqDistMax,
	ReqTargetOrderInList,
	TESTEVENT,

	//O:Defense
	// CheckDistanceMin,
	// CheckTargetOrderInList,
	// Attack

	//O:FireForSupression
	// CheckExecIsNot(Ianks, DefensiveVehicle, Artillery); //its in another layer
	ReqExecutorTypeInList, //BitArray
	// CheckSiht();
	// CheckRange();
	// DurabilityTest(Enemy);
	// AreaAttack(ammo: 3, !CheckSight, FI: Mult(1.5), accuracy: Set(1));

	//O:Fire
	// CheckSight();
	// CheckRange();
	// Attack(ammo: 1);

	//O:Smoke
	// CheckSight();
	// CheckRange();
	// SetSmoke(ammo: 1);

	//O:ArtilleryFireRedirection
	// Check art.Enemy.Type != Plane
	// Check art.CurOrder != FFS
	// CheckSight(art.Enemy);

	Attack,
	SetSmoke,
	DurabilityTest,
}

// Do flags???
public enum EventParamKeys : byte
{
	None,
	Distance,
	OrderSet,
}

public enum ExecutionParamKeys : byte
{
	None,
	TESTKEY,
}

public static class Params
{
	public static readonly Dictionary<Events, EventParamKeys> EventKeys = new()
	{
		[Events.ReqDistMin] = EventParamKeys.Distance,
		[Events.ReqDistMax] = EventParamKeys.Distance,
		[Events.ReqTargetOrderInList] = EventParamKeys.OrderSet
	};

	public static readonly Dictionary<Events, ExecutionParamKeys> ExecutionKeys = new()
	{
		[Events.TESTEVENT] = ExecutionParamKeys.TESTKEY,
	};
}

public readonly ref struct OrderEvent((ushort OrderId, ushort Index) key, Session data)
{
	public Order<Events> Order => data.Orders[key.OrderId];
	public Events Id => Order.Events[key.Index];

	public EventParamKeys EventParamKey => Params.EventKeys.TryGetValue(Id, out var param) ? param : EventParamKeys.None;
	public readonly ExecutionParamKeys ExecutionParamKey => Params.ExecutionKeys.TryGetValue(Id, out var param) ? param : ExecutionParamKeys.None;

	private EventParamValues Vars => data.EventParamValues;
	public byte MinDistance { get => Vars.Byte[key]; set => Vars.Byte[key] = value; }
	public byte MaxDistance { get => Vars.Byte[key]; set => Vars.Byte[key] = value; }
	public BitArray OrderSet { get => Vars.BitSet[key]; set => Vars.BitSet[key] = value; }
	public BitArray SquadTypeSet { get => Vars.BitSet[key]; set => Vars.BitSet[key] = value; }
}

public readonly ref struct Execution((ushort TurnIndex, ushort ExecutorId) key, Session session)
{
	public ushort TurnIndex => key.TurnIndex;
	public ushort ExecutorId => key.ExecutorId;
	public readonly ushort OrderId => session.Turns[key];

	public Squad Executor => session.Squad(ExecutorId);

	public ExecutionEvent Event(ushort index) => new((TurnIndex, ExecutorId, index), session);
}

public readonly ref struct ExecutionEvent((ushort TurnIndex, ushort ExecutorId, ushort Index) key, Session s)
{
	private ExecutionParamValues Vars => s.ExecutionParamValues;
	public ushort TargetSquadId { get => Vars.UShort[key]; set => Vars.UShort[key] = value; }
}
