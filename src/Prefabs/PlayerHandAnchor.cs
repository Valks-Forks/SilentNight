using Godot;
using System;

public partial class PlayerHandAnchor : Node2D
{
	[Export] private Vector2 _defaultDirection = Vector2.Right;

	public override void _Process(double delta)
	{
		var cursorPosition = GetGlobalMousePosition();
		var rotationAngle = GlobalPosition.AngleToPoint(cursorPosition);
		Rotation = rotationAngle;
	}
}
