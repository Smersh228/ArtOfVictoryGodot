namespace Core;

public abstract class Session<TEvents, TData>(Army[] Armies) where TEvents : Enum
{
	public uint Counter { get; } = 0;
	public Dictionary<Army, List<Turn<TData>>> Turns { get; } = GetDict(Armies);

	private static Dictionary<Army, List<Turn<TData>>> GetDict(Army[] Armies)
	{
		Dictionary<Army, List<Turn<TData>>> dict = new(Armies.Length);
		foreach (var army in Armies) dict.Add(army, []);
		return dict;
	}

	public bool Add(Army army, Turn<TData> turn)
	{
		if (Turns[army].Count == Counter)
		{
			Turns[army].Add(turn);
			return true;
		}
		else return false;
	}

	protected abstract bool Execute(TEvents e, TData d);

	protected void Execute(Order<TEvents, TData> order, TData data)
	{
		foreach (TEvents e in order.Events) Execute(e, data);
	}
}
