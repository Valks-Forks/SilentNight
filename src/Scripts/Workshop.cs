using Godot;
using System;

public partial class Workshop : Node2D
{
	public override void _Ready()
	{
		base._Ready();

		GameplayManager.Instance.Workshop = this;
	}
}
