namespace Core.Berlin;

public enum Events : byte
{
	Attack,
	SetSmoke,
	DurabilityTest,
}

public class GameState(Army[] armies) : Core.Session<Events, Order.Data>(armies)
{
	public required Squads Squads { get; init; }

	public required Orders Orders { get; init; } // 1sq = 1hod = 1order

	public required Map Map { get; init; }

	// Functions

	protected override bool Execute(Events e, Order.Data data) => e switch
	{
		Events.Attack => Attack(data.TargetId, data.ExecutorId) == AttackResult.Success,
		Events.SetSmoke => SetSmoke(data.TargetPos),
		Events.DurabilityTest => Squads.DurabilityTest(data.TargetId),
		_ => false,
	};

	public bool Observe(Pos from, Pos to)
	{
		foreach (var pos in Map.Raycast(from, to))
		{
			if (Map.Registry[Map.Keys[pos]].Capabilities.Barrier)
				return false;
		}
		return true;
	}

	public bool Observe(ushort fromId, ushort toId)
		=> Observe(Squads[fromId].Pos, Squads[toId].Pos);

	public bool FriendObserve(ushort id, Pos pos)
	{
		return Squads.Friends(id).Any(fId => Observe(Squads[fId].Pos, pos));
	}

	public bool SetSmoke(Pos pos)
	{
		Map.IsOnSmoke[pos] = true;
		return true;
	}

	public bool IsInSector60(ushort target, ushort attacker)
		=> Map.IsInSector60(Squads[target].Pos, Squads[attacker].Pos, Orders.Data[attacker].Direction);

	public AttackResult Attack(ushort target, ushort attacker, byte cost = 1, float fpMult = 1f, byte? accuracySet = null)
	{
		if (IsInSector60(target, attacker))
		{
			return Squads.Attack(attacker, target, cost, fpMult, accuracySet);
		}
		else return AttackResult.Unreachable;
	}

	public void RecoveryTests()
	{
		var flags = Squads.FireSupression;
		for (ushort id = 0; id < flags.Length; id++)
		{
			if (flags[id]) Squads.DurabilityTest(id);
		}
	}

	public void DurabilityTest(ushort id, Action<ushort> onFail)
	{
		var isPassed = Squads.DurabilityTest(id);
		if (!isPassed) onFail(id);
	}

	public void StopExecution(ushort id)
	{
		Orders.Stopped[id] = true;
	}

	public byte Distance(ushort fromId, ushort toId)
	{
		return Map.Distance(Squads[fromId].Pos, Squads[toId].Pos);
	}
}
