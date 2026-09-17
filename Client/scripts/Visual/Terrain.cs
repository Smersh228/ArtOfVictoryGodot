using Godot;
using System;
using System.Collections.Generic;
using Core;

namespace Visual;

public partial class Map : Node3D
{
	public readonly Dictionary<byte, Node3D> Registry;
	public readonly Dictionary<Pos, Node3D> Models;

	public readonly Dictionary<Node, Pos> Positions;

	public required Action<Pos> Select { get; init; }
	public required Action<Pos> Deselect { get; init; }

	public Map(Dictionary<byte, Node3D> registry, Core.Berlin.Map map)
	{
		Registry = registry;
		Models = [];
		Positions = [];
		foreach (var pos in map.EnumerateRadius())
		{
			Vector3 coord = new(pos.Vec2.X, 0, pos.Vec2.Y);//Visual.Models.PosToWorld(pos);
			var key = map.Keys[pos];
			Node3D model = (Node3D)Registry[key].Duplicate();
			model.Position = coord;
			Models.Add(pos, model);
			Positions.Add(model, pos);
		}
		Models.TrimExcess();
	}

	public override void _Ready()
	{
		foreach (var model in Models.Values)
			AddChild(model);
	}
}
