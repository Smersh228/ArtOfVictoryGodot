using Godot;

public class Interactor(Core.Pos[] Positions, View View)
{
	public FreeCam Cam = new();
	readonly Selectable<Core.Pos> tile = new();
	readonly Selectable<ushort> squad = new();

	public Interactor(Core.Pos[] Positions, View View, IUI UI) : this(Positions, View)
	{
		tile.OnSelect += UI.UpdateTile;
		tile.OnDeselect += pos => UI.HideTile();

		tile.OnSelect += View.TileSelect;
		tile.OnDeselect += View.TileDeselect;

		squad.OnSelect += UI.UpdateSquad;
		squad.OnDeselect += id => UI.HideSquad();

		squad.OnSelect += View.SquadSelect;
		squad.OnDeselect += View.SquadDeselect;

		UI.OnOrder += SetOrder;
		UI.OnTurn += EndTurn;
	}

	public void EndTurn()
	{

	}

	public void SetOrder(byte orderKey)
	{
		if (squad.Empty) return;

		//ushort forId = Squad.Field ?? 0;
		//Turn.OrderKeys[forId] = orderKey;
		//Turn.Data[forId] = data;
	}

	public void Touch()
	{
		var node = Cam.RayCastSquad();

		if (node is null)
		{
			return;
		}
		else if (View.Positions.ContainsKey(node))
		{
			ProcessTile(node);
		}
		else if (View.Ids.ContainsKey(node))
		{
			ProcessSquad(node);
		}
	}

	public void ProcessTile(Node node)
	{
		var pos = View.Positions[node];

		switch (tile.Cmp(pos))
		{
			case Diff.Add:
				tile.Select(pos); break;
			case Diff.Mod:
				squad.Deselect();
				tile.Set(pos);
				break;
			case Diff.None:
				if (squad.Empty)
				{
					tile.Deselect();
				}
				else squad.Deselect();
				break;
		}
	}

	public void ProcessSquad(Node node)
	{
		var id = View.Ids[node];
		var pos = Positions[id];

		switch (tile.Cmp(pos))
		{
			case Diff.Add:
				tile.Select(pos);
				break;
			case Diff.Mod:
				tile.Set(pos);
				break;
		}
		switch (squad.Cmp(id))
		{
			case Diff.Add:
				squad.Select(id);
				break;
			case Diff.Mod:
				squad.Set(id);
				break;
			case Diff.None:
				squad.Deselect();
				tile.Deselect();
				break;
		}
	}
}
