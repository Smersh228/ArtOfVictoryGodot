using Godot;
using System;
using Core.Berlin;

namespace Berlin;

public partial class UI : Control, IUI
{
	public Session Session;

	public void UpdateTile(Core.Pos pos)
	{
		Tile tile = Session.Tile(pos);
		GetNode<Label>("%Flags").Text = $"[{tile.Pos.L1} ; {tile.Pos.L2}] {tile.Flags}";
		Tile.Show();
	}

	public void UpdateSquad(ushort id)
	{
		Squad squad = Session.Squad(id);
		GetNode<Label>("%Data").Text = squad.ID.ToString();
		int selectedOrderId = 0;

		// orders
		var orderlist = GetNode<ItemList>("%OrderList");
		orderlist.Clear();
		for (int i = 0; i < squad.OrderSet.Length; i++)
		{
			if (squad.OrderSet[i]) orderlist.AddItem("Order " + i.ToString());
		}
		orderlist.Select(0);

		//TODO: event params

		// execution params
		foreach (var param in Params.GetChildren()) Params.RemoveChild(param);
		var events = Session.Orders[selectedOrderId].Events;
		for (int i = 0; i < events.Length; i++)
		{
			Events Id = events[i];
			if (Core.Berlin.Params.ExecutionKeys.TryGetValue(Id, out var param))
			{
				LineEdit l = new()
				{
					PlaceholderText = param.ToString(),
				};
				Params.AddChild(l);
			}
		}

		Squad.Show();
	}

	public void HideTile() => Tile.Hide();

	public void HideSquad() => Squad.Hide();

	Control Tile => GetNode<Control>("%Tile");
	Control Squad => GetNode<Control>("%Squad");
	HFlowContainer Params => GetNode<HFlowContainer>("%Params");

	public event Action<byte> OnOrder;

	public event Action OnTurn;
}
