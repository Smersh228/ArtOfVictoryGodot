using Godot;
using System.Collections.Generic;

public static class SessionFactory
{
	public static Node Create(Core.RuleSets RS) => RS switch
	{
		Core.RuleSets.Berlin => TESTBerlinScene(),
		_ => new Label() { Text = "INVALID SESSION" },
	};

	public static View LoadModels(Core.Berlin.Session session)
	{
		var tileSet = TileModels();
		var (tiles, Positions) = Map(tileSet, session.Map);
		var squadSet = SquadModels();
		var (squads, Ids) = Squads(squadSet, session.Squads);
		View view = new(
			TileSet: tileSet,
			Tiles: tiles,
			Positions: Positions,
			SquadSet: squadSet,
			Squads: squads,
			Ids: Ids,
			Names: []);
		return view;
	}

	public static Node3D[] TileModels()
	{
		string pack = "cuboid";
		Dictionary<string, byte> names = new()
		{
			["Plains"] = 0,
			["Bushes"] = 1,
			["Swamp"] = 2,
			["River"] = 3,
			["Road"] = 4,
			["Farm"] = 5,
			["RiverRoad"] = 6,
			["Lake"] = 7,
			["Stones"] = 8,
			["Ravine"] = 9,
			["SparseForest"] = 10,
			["Forest"] = 11,
		};

		const float gapScale = 2f / global::Models.Root3;

		var tiles = new Node3D[names.Count];

		string pathT = $"scenes/tiles/tile.tscn";
		PackedScene baseScene = GD.Load<PackedScene>(pathT);
		foreach (var name in names)
		{
			var tile = baseScene.Instantiate<StaticBody3D>();
			tile.Scale = new(gapScale, 1f, gapScale);

			Node3D model = GD.Load<PackedScene>($"scenes/tiles/{pack}/models/{name.Key}.tscn").Instantiate<Node3D>();
			tile.AddChild(model);
			tile.GetChild<AnimationPlayer>(1).RootNode = "../Model";
			tiles[name.Value] = tile;
		}

		return [.. tiles];
	}

	public static Node3D[] SquadModels()
	{
		string pack = "paper";
		Dictionary<string, byte> names = new()
		{
			["squad"] = 0,
		};

		Node3D[] squads = new Node3D[names.Count];
		foreach (var name in names)
		{
			string path = $"scenes/squads/{pack}/{name.Key}.tscn";
			Node3D model = GD.Load<PackedScene>(path).Instantiate<Node3D>();
			squads[name.Value] = model;
		}

		return squads;
	}

	public static (Dictionary<Core.Pos, Node3D> Models, Dictionary<Node, Core.Pos> Positions) Map(Node3D[] set, Core.Berlin.Map map)
	{
		Dictionary<Core.Pos, Node3D> Models = [];
		Dictionary<Node, Core.Pos> Positions = [];

		foreach ((Core.Pos pos, ushort key) in map.Key)
		{
			Vector3 coord = new(pos.Vec2.X, 0, pos.Vec2.Y);
			Node3D model = (Node3D)set[key].Duplicate();
			model.Position = coord;
			Models.Add(pos, model);
			Positions.Add(model, pos);
		}
		Models.TrimExcess();
		return (Models, Positions);
	}

	public static (Node3D[] Models, Dictionary<Node, ushort> Ids) Squads(Node3D[] set, Core.Berlin.Squads squads)
	{
		var count = squads.Key.Length;
		Node3D[] Models = new Node3D[count];
		Dictionary<Node, ushort> Ids = new(count);

		for (ushort id = 0; id < count; id++)
		{
			Core.Pos p = squads.Positions[id];
			ushort key = squads.Key[id];

			Node3D model = (Node3D)set[key].Duplicate();
			model.Position = new(p.Vec2.X, 0, p.Vec2.Y);
			Models[id] = model;
			Ids.Add(model, id);
		}
		return (Models, Ids);
	}


	private static Node TESTBerlinScene()
	{
		Core.Players players = new([Core.Army.USSR, Core.Army.Germany]);
		Core.Berlin.Session session = new(
			Players: players,
			Turns: [],
			TileSet: Core.Berlin.LoaderTEST.TileSet(),
			Map: Core.Berlin.LoaderTEST.TestMap(),
			SquadSet: Core.Berlin.LoaderTEST.SquadSet(),
			SquadOrders: Core.Berlin.LoaderTEST.SquadOrders(),
			Squads: Core.Berlin.LoaderTEST.TestSquads(),
			Orders: Core.Berlin.LoaderTEST.Orders(),
			EventParamValues: Core.Berlin.LoaderTEST.EventParamValues(),
			ExecutionParamValues: Core.Berlin.LoaderTEST.ExecutionParamValues());

		View view = LoadModels(session);

		var sc = GD.Load<PackedScene>("scenes/guis/berlin.tscn");
		Berlin.UI ui = sc.Instantiate<Berlin.UI>();
		ui.Session = session;

		return new Berlin.Scene(session, view, ui);
	}
}
