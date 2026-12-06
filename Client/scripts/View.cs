using Godot;
using System;
using System.Collections.Generic;

public record View(
	Node3D[] TileSet,
	Dictionary<Core.Pos, Node3D> Tiles,
	Dictionary<Node, Core.Pos> Positions,
	Node3D[] SquadSet,
	Node3D[] Squads,
	Dictionary<Node, ushort> Ids,
	Dictionary<string, string> Names)
{
	public void TileSelect(Core.Pos pos)
	{
		var animator = Tiles[pos].GetChild<AnimationPlayer>(1);
		animator.Play("SelectUp");
	}

	public void TileDeselect(Core.Pos pos)
	{
		var animator = Tiles[pos].GetChild<AnimationPlayer>(1);
		animator.PlayBackwards("SelectUp");
	}

	public Action<ushort> SquadSelect;
	public Action<ushort> SquadDeselect;
};

public static class Models
{
	public const float
	Root3 = 1.732051f,
	XStep = Root3,
	ZStep = 0.75f,

	HexW = Root3,
	HexH = 2,

	HStep = Root3 / 2f,
	VStep1 = 4f / 2f,
	VStep2 = 1f;

	public static Vector3 PosToWorld(Core.Pos pos)
	{
		float x = HStep * pos.L1;
		float vOffset = -((pos.L1 / 2f) + pos.L2);
		float z = VStep2 * vOffset;
		return new(x, 0, z);
	}
}
