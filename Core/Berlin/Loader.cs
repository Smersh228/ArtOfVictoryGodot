namespace Core.Berlin;

public static class LoaderTEST
{
	public static Tiles TileSet()
	{
		Flags[] arr = (Flags[])System.Array.CreateInstance(typeof(Flags), 12);
		arr[0] = Flags.Barrier;
		return new(arr);
	}

	public static SquadSet SquadSet()
	{
		SquadSet set = new(
			[Core.Army.USSR, Core.Army.Germany],
			[Type.Trooper, Type.GroundVehicle],
			[120, 120],
			[120, 120],
			[new(), new()],
			[10, 5],
			[4, 4],
			[new(), new()]
		);
		return set;
	}

	public static Order<Events>[] Orders()
	{
		Order<Events>
		order0 = new([Events.TESTEVENT, Events.CheckTargetOrderInList]),
		order1 = new([Events.SetSmoke]);
		return [order0, order1];
	}

	public static EventParamValues EventParamValues()
	{
		return new(
			Byte: [],
			Short: [],
			BitSet: new()
			{
				[(0, 1)] = new([true, true])
			});
	}

	public static ExecutionParamValues ExecutionParamValues()
	{
		return new(Byte: [], Short: [], UShort: [], BitSet: []);
	}

	public static SquadOrders SquadOrders()
	{
		System.Collections.BitArray
		s1 = new([true, true]),
		s2 = new([false, true]);
		SquadOrders orders = new([s1, s2]);
		return orders;
	}

	//dynamic data
	public static Map TestMap()
	{
		Map map = new(4)
		{
			Key = new()
			{
				[new(0, 0)] = 0,
				[new(0, 1)] = 1,
				[new(1, 0)] = 2,
				[new(1, 1)] = 3,
			},
			isSmoked = []
		};
		return map;
	}

	public static Squads TestSquads()
	{
		Squads squads = new(2)
		{
			Key = [0, 0],
			Positions = [new(0, 0), new(1, 1)]
		};
		return squads;
	}
}
