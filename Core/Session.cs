namespace Core;

public abstract record class Session(Players Players, Turns Turns)
{
	public ushort Turn { get; private set; }

	public bool AddTurn(ushort playerId, ushort[] orderIds, ExecutionParamValues execParams)
	{
		throw new NotImplementedException();
	}

	protected abstract bool Execute((ushort turnId, ushort executorId) key);
}
