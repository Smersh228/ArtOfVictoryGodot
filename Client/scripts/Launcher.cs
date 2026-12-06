using System;
using Godot;

public partial class Launcher : CenterContainer
{
	OptionButton RuleSets => GetNode<OptionButton>("%RuleSets");
	static string[] RsNames => Enum.GetNames<Core.RuleSets>();

	Button PlayButton => GetNode<Button>("%PlayButton");

	public override void _Ready()
	{
		for (int i = 0; i < RsNames.Length; i++)
		{
			RuleSets.AddItem(RsNames[i], i);
		}

		PlayButton.Pressed += Start;
	}

	public void Start()
	{
		var rs = Enum.Parse<Core.RuleSets>(RsNames[RuleSets.Selected]);

		Node scene = SessionFactory.Create(rs);

		GetNode("/root").GetChild(0).ReplaceBy(scene);
		QueueFree();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
