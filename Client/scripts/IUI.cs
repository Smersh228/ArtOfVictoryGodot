using System;

public interface IUI
{
	void UpdateTile(Core.Pos pos);

	void UpdateSquad(ushort id);

	void HideTile();

	void HideSquad();

	public event Action<byte> OnOrder;

	public event Action OnTurn;
}
