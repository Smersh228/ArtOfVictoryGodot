using Godot;
using Core.Berlin;

namespace Berlin;

// is it controller actually?
public partial class Scene(Session session, View view, UI ui) : Node
{
	readonly Interactor interactor = new(session.Squads.Positions, view, ui);

	public override void _Ready()
	{
		AddChild(ui);
		AddChild(interactor.Cam);

		foreach (Node3D tile in view.Tiles.Values) AddChild(tile);
		foreach (Node3D squad in view.Squads) AddChild(squad);

		AddChild(new DirectionalLight3D()
		{
			Rotation = new(10f, 1f, 1f)
		});
	}

	public override void _Input(InputEvent @event)
	{
		if (@event is InputEventMouse click)
		{
			if (!click.IsReleased())
			{
				interactor.Touch();
			}
		}
	}
}
