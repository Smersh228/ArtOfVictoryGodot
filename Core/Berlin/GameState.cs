using System.Collections;

namespace Core.Berlin;

public record class Session(Players Players, Turns Turns, Tiles TileSet, Map Map, SquadSet SquadSet, SquadOrders SquadOrders, Squads Squads, Order<Events>[] Orders, EventParamValues EventParamValues, ExecutionParamValues ExecutionParamValues) : Core.Session(Players, Turns)
{
	public Squad Squad(ushort id) => new(id, this);
	public Tile Tile(Pos Pos) => new(Pos, this);
	public OrderEvent Event(ushort orderId, ushort index) => new((orderId, index), this);
	public Execution Execution(ushort turnId, ushort squadId) => new((turnId, squadId), this);

	// add current execution state DB
	protected override bool Execute((ushort turnId, ushort executorId) key)
	{
		var exec = Execution(key.turnId, key.executorId);
		var order = Orders[exec.OrderId];
		for (byte index = 0; index < order.Events.Length; index++)
		{
			switch (order.Events[index])
			{
				case Events.ReqDistMin:
					if (ReqDistMin(exec, index)) continue;
					else return false;
				case Events.ReqDistMax:
					if (ReqDistMax(exec, index)) continue;
					else return false;
				case Events.ReqTargetOrderInList:
					if (ReqTargetOrderInList(key.turnId, exec, index)) continue;
					else return false;
				case Events.ReqExecutorTypeInList:
					if (ReqExecutorTypeInList(exec, index)) continue;
					else return false;
			}
		}
		return true;
	}

	public bool ReqDistMin(Execution ctx, byte index)
	{
		Pos from = ctx.Executor.Pos;
		ushort targetId = ctx.Event(index).TargetSquadId;
		Pos to = Squad(targetId).Pos;
		byte distance = from.Distance(to);
		byte min = Event(ctx.OrderId, index).MinDistance;
		return distance >= min;
	}

	public bool ReqDistMax(Execution ctx, byte index)
	{
		Pos from = ctx.Executor.Pos;
		ushort targetId = ctx.Event(index).TargetSquadId;
		Pos to = Squad(targetId).Pos;
		byte distance = from.Distance(to);
		byte max = Event(ctx.OrderId, index).MaxDistance;
		return distance <= max;
	}

	public bool ReqTargetOrderInList(ushort turnId, Execution ctx, byte index)
	{
		var targetExecution = Execution(turnId, ctx.Event(index).TargetSquadId);
		BitArray orderList = Event(ctx.OrderId, index).OrderSet;
		return orderList[targetExecution.OrderId];
	}

	public bool ReqExecutorTypeInList(Execution ctx, byte index)
	{
		Type type = ctx.Executor.Type;
		byte typeIndex = (byte)type;
		OrderEvent oe = Event(ctx.OrderId, index);
		return oe.SquadTypeSet[typeIndex];
	}

	public AttackResult Attack(ushort attackerId, ushort targetId, byte cost = 1, float fpMult = 1f, byte? accuracySet = null)
	{
		var attacker = Squad(attackerId);
		var target = Squad(targetId);

		if (!attacker.Sector60(target.Pos)) return AttackResult.Unreachable;

		// 0 check ammo
		if (attacker.Ammo < cost) return AttackResult.NoAmmo;
		attacker.AmmoLoss += cost;
		// 1 count target defense
		// 2 count view line and distance to target
		byte distance = attacker.Pos.Distance(target.Pos);
		if (attacker.FirePower.Range < distance)
			return AttackResult.Unreachable;
		// 3 get target type
		// 4 get fire power (as D6 count) (intensity)
		var fp = (byte)MathF.Floor(attacker.FP(target) * fpMult);
		if (fp == 0) return AttackResult.LowPower;
		// 5 roll dices
		// 6 compare rolls with accuracy
		byte acc;
		if (accuracySet.HasValue)
		{
			acc = accuracySet.Value;
		}
		else acc = attacker.FirePower.Accuracy[distance - 1];
		// 7 remove dices > accuracy for distance
		// 8 other dices counts as attacks
		int attackCount = Dices.D6.Roll(fp).Count(max: acc);
		if (attackCount == 0) return AttackResult.Miss;
		// 9 attacks count -= targets defense, compute new defense
		if (target.Armor >= attackCount)
			return AttackResult.NoPenetration;
		attackCount -= target.Armor;
		// 10 now attacks counts as hits
		// 11 each hit removes durability count / loss
		target.Loss += (byte)attackCount;
		return AttackResult.Success;
	}

	///<summary> Returns <c>isPassed</c> bool </summary>
	public bool DurabilityTest(ushort id)
	{
		var squad = Squad(id);
		var count = squad.Durability.Rolls;
		var roll = Dices.D6.Roll(count).Sum();
		if (roll <= squad.DurabilityValue)
		{
			squad.FireSupression = false;
			return true;
		}
		else
		{
			squad.FireSupression = true;
			squad.Loss += 1;
			return false;
		}
	}

	public void DurabilityTest(ushort id, Action<ushort> onFail)
	{
		bool isPassed = DurabilityTest(id);
		if (!isPassed) onFail(id);
	}

	public void RecoveryTests()
	{
		BitArray supression = Squads.FireSupression;
		for (ushort id = 0; id < supression.Length; id++)
		{
			if (supression[id]) DurabilityTest(id);
		}
	}

	public bool Observe(Pos from, Pos to) => from.Raycast(to).Any(pos => Tile(pos).Flags.HasFlag(Flags.Barrier));

	public bool Observe(ushort fromId, ushort toId) => Observe(Squad(fromId).Pos, Squad(toId).Pos);
}
